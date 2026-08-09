using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SaccoCore.Application.Common.Interfaces;

namespace SaccoCore.Infrastructure.Services;

public class MpesaDarajaOptions
{
    public const string SectionName = "MpesaDaraja";

    public string ConsumerKey { get; set; } = string.Empty;
    public string ConsumerSecret { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public string Passkey { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
}

/// <summary>
/// M-Pesa Daraja STK Push (Lipa Na M-Pesa Online) integration: authenticates via OAuth client
/// credentials, then initiates a customer prompt to pay. The actual payment result arrives later
/// via the CallbackUrl webhook, not in the response to this call - a successful response here
/// only means the prompt was sent to the customer's phone.
/// </summary>
public class MpesaDarajaService : IMpesaService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly MpesaDarajaOptions _options;
    private readonly ILogger<MpesaDarajaService> _logger;

    public MpesaDarajaService(HttpClient httpClient, IOptions<MpesaDarajaOptions> options, ILogger<MpesaDarajaService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;

        if (!string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }
    }

    public async Task<StkPushResult> InitiateStkPushAsync(StkPushRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var accessToken = await GetAccessTokenAsync(cancellationToken);

            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var password = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.ShortCode}{_options.Passkey}{timestamp}"));

            var payload = new StkPushRequestPayload(
                _options.ShortCode,
                password,
                timestamp,
                "CustomerPayBillOnline",
                (long)request.Amount,
                request.PhoneNumber,
                _options.ShortCode,
                request.PhoneNumber,
                _options.CallbackUrl,
                request.AccountReference,
                request.TransactionDescription);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "mpesa/stkpush/v1/processrequest")
            {
                Content = JsonContent.Create(payload, options: JsonOptions),
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("M-Pesa STK push failed with status {StatusCode}: {Body}", response.StatusCode, body);
                var error = JsonSerializer.Deserialize<StkPushErrorResponse>(body, JsonOptions);
                return new StkPushResult(false, null, null, error?.ErrorMessage ?? "M-Pesa STK push request failed.");
            }

            var result = JsonSerializer.Deserialize<StkPushSuccessResponse>(body, JsonOptions)
                ?? throw new InvalidOperationException("Unexpected empty response from M-Pesa.");

            return new StkPushResult(true, result.MerchantRequestID, result.CheckoutRequestID, null);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Unexpected error while initiating an M-Pesa STK push.");
            return new StkPushResult(false, null, null, "An unexpected error occurred while contacting M-Pesa.");
        }
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.ConsumerKey}:{_options.ConsumerSecret}"));

        using var request = new HttpRequestMessage(HttpMethod.Get, "oauth/v1/generate?grant_type=client_credentials");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<OAuthTokenResponse>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Unexpected empty response from the M-Pesa OAuth endpoint.");

        return token.AccessToken;
    }

    private sealed record OAuthTokenResponse([property: JsonPropertyName("access_token")] string AccessToken);

    private sealed record StkPushRequestPayload(
        [property: JsonPropertyName("BusinessShortCode")] string BusinessShortCode,
        [property: JsonPropertyName("Password")] string Password,
        [property: JsonPropertyName("Timestamp")] string Timestamp,
        [property: JsonPropertyName("TransactionType")] string TransactionType,
        [property: JsonPropertyName("Amount")] long Amount,
        [property: JsonPropertyName("PartyA")] string PartyA,
        [property: JsonPropertyName("PartyB")] string PartyB,
        [property: JsonPropertyName("PhoneNumber")] string PhoneNumber,
        [property: JsonPropertyName("CallBackURL")] string CallBackUrl,
        [property: JsonPropertyName("AccountReference")] string AccountReference,
        [property: JsonPropertyName("TransactionDesc")] string TransactionDesc);

    private sealed record StkPushSuccessResponse(
        [property: JsonPropertyName("MerchantRequestID")] string MerchantRequestID,
        [property: JsonPropertyName("CheckoutRequestID")] string CheckoutRequestID);

    private sealed record StkPushErrorResponse(
        [property: JsonPropertyName("errorMessage")] string? ErrorMessage);
}
