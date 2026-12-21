using System.Net;
using System.Net.Http.Json;
using DevTrack.Features.Access.Auth;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;
using DevTrack.Shared.Security;
using DevTrack.WebApp.Features.Auth;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Shared.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevTrack.Domain.Tests;

public class FeatureHttpBoundaryTests
{
    [Theory]
    [InlineData("{}")]
    [InlineData("{\"accessToken\":null}")]
    [InlineData("{\"accessToken\":\"\"}")]
    [InlineData("{\"accessToken\":\" \"}")]
    public async Task Login_RejectsSuccessfulResponsesWithoutCredentials(string body)
    {
        using var handler = new Handler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json")
        }));
        var action = new LoginApiAction(new ClientFactory(handler), NullLogger<LoginApiAction>.Instance);

        var result = await action.ExecuteAsync(new LoginRequest("user", "password"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrorCodes.InvalidResponse, result.ErrorCode);
        Assert.Null(result.Data);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FeatureCalls_PropagateCancellationToTransport(bool isPost)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new Handler(async (_, token) =>
        {
            started.SetResult();
            await Task.Delay(Timeout.Infinite, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var client = new BatchApiClient(new ClientFactory(handler), NullLogger<BatchApiClient>.Instance);
        using var cancellation = new CancellationTokenSource();
        var pending = CallAsync(client, isPost, cancellation.Token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ServerErrors_ReturnSafeResultsWithoutExposingResponseDetails(bool isPost)
    {
        const string internalDetails = "private database exception details";
        using var handler = new Handler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent(internalDetails)
        }));
        var client = new BatchApiClient(new ClientFactory(handler), NullLogger<BatchApiClient>.Instance);

        var result = await CallAsync(client, isPost, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.DoesNotContain(internalDetails, result.Message);
        Assert.Equal("Unable to complete the API request. Please try again.", result.Message);
    }

    [Fact]
    public async Task ExpectedApiFailure_PreservesTheBusinessReason()
    {
        using var handler = new Handler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = JsonContent.Create(Result<BatchResponse>.Failure("Batch name is required."))
        }));
        var client = new BatchApiClient(new ClientFactory(handler), NullLogger<BatchApiClient>.Instance);

        var result = await client.CreateBatchAsync(new BatchRequest());

        Assert.True(result.IsFailure);
        Assert.Equal("Batch name is required.", result.Message);
    }

    private static async Task<Result> CallAsync(BatchApiClient client, bool isPost, CancellationToken cancellationToken)
    {
        return isPost
            ? await client.CreateBatchAsync(new BatchRequest(), cancellationToken)
            : await client.GetBatchesAsync(new PaginationRequest(), cancellationToken);
    }

    private sealed class ClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            Assert.Equal(ApiClientBase.ClientName, name);
            return new HttpClient(handler, disposeHandler: false) { BaseAddress = new Uri("https://localhost") };
        }
    }

    private sealed class Handler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return await send(request, cancellationToken);
        }
    }
}
