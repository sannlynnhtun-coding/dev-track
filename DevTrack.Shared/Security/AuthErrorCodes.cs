namespace DevTrack.Shared.Security;

public static class AuthErrorCodes
{
    public const string InvalidRequest = "invalid-request";
    #region Authentication outcome codes

    public const string Unauthorized = "Auth.Unauthorized";
    public const string InvalidResponse = "Auth.InvalidResponse";
    public const string ApiFailure = "Auth.ApiFailure";

    #endregion
}
