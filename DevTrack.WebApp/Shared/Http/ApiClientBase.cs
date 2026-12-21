using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DevTrack.Shared;

namespace DevTrack.WebApp.Shared.Http;

public abstract class ApiClientBase(IHttpClientFactory httpClientFactory, ILogger logger)
{
    public const string ClientName = "DevTrackApi";
    private const string RequestFailure = "Unable to complete the API request. Please try again.";
    private const string InvalidResponse = "The API returned an invalid response. Please try again.";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected async Task<TResponse> GetAsync<TResponse>(string requestUri, Func<string, TResponse> failure,
        CancellationToken cancellationToken) where TResponse : Result
    {
        try
        {
            using var client = httpClientFactory.CreateClient(ClientName);
            using var response = await client.GetAsync(requestUri, cancellationToken);
            return await ReadResponseAsync(response, failure, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "GetAsync => API transport failed.");
            return failure(RequestFailure);
        }
    }

    protected async Task<TResponse> PostAsync<TRequest, TResponse>(string requestUri, TRequest request,
        Func<string, TResponse> failure, CancellationToken cancellationToken) where TResponse : Result
    {
        try
        {
            using var client = httpClientFactory.CreateClient(ClientName);
            using var response = await client.PostAsJsonAsync(requestUri, request, JsonOptions, cancellationToken);
            return await ReadResponseAsync(response, failure, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "PostAsync => API transport failed.");
            return failure(RequestFailure);
        }
    }

    protected static string WithPagination(string requestUri, PaginationRequest request)
        => $"{requestUri}?PageNumber={request.PageNumber}&PageSize={request.PageSize}";

    private async Task<TResponse> ReadResponseAsync<TResponse>(HttpResponseMessage response,
        Func<string, TResponse> failure, CancellationToken cancellationToken) where TResponse : Result
    {
        if ((int)response.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError("ReadResponseAsync => API operation failed. StatusCode={StatusCode}", (int)response.StatusCode);
            return failure(RequestFailure);
        }

        try
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);
            if (result is not null && !string.IsNullOrWhiteSpace(result.Message)
                && (response.IsSuccessStatusCode || result.IsFailure))
            {
                return result;
            }
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "ReadResponseAsync => Invalid API response. StatusCode={StatusCode}", (int)response.StatusCode);
            return failure(response.IsSuccessStatusCode ? InvalidResponse : RequestFailure);
        }

        logger.LogWarning("ReadResponseAsync => API response rejected. StatusCode={StatusCode}", (int)response.StatusCode);
        return failure(response.StatusCode == HttpStatusCode.NotFound
            ? "The requested item was not found." : response.IsSuccessStatusCode ? InvalidResponse : RequestFailure);
    }
}
