namespace SaccoCore.Mobile.Services;

/// <summary>
/// Carries a user-facing message extracted from the Api's error response body, so view models
/// can catch this specifically and show it directly rather than a raw HttpRequestException.
/// </summary>
public class ApiException : Exception
{
    public ApiException(string message) : base(message)
    {
    }
}
