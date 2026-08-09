using System.Net.Http.Json;
using System.Text.Json;
using SaccoCore.Mobile.Models;

namespace SaccoCore.Mobile.Services;

public class ApiService : IApiService
{
    // The Api serializes with System.Text.Json's Web defaults (camelCase, case-insensitive
    // matching) - the client must match that or response deserialization silently produces
    // all-default objects instead of a visible error.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MemberBalance> GetMemberBalanceAsync(Guid memberId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"members/{memberId}/balance", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<MemberBalance>(JsonOptions, cancellationToken)
            ?? throw new ApiException("The server returned an empty response.");
    }

    public async Task<Guid> ApplyForLoanAsync(LoanApplicationRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("loans", request, JsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<Guid>(JsonOptions, cancellationToken);
    }

    public async Task<StkPushResult> InitiateMpesaStkPushAsync(MpesaStkPushRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("payments/mpesa/stk-push", request, JsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<StkPushResult>(JsonOptions, cancellationToken)
            ?? throw new ApiException("The server returned an empty response.");
    }

    public async Task ConfirmRepaymentAsync(Guid loanId, PostRepaymentRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync($"loans/{loanId}/repayments", request, JsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        throw new ApiException(await ExtractErrorMessageAsync(response, cancellationToken));
    }

    // Mirrors the Api's ExceptionHandlingMiddleware response shapes: { errors: string[] } for
    // validation failures, { error: string } for not-found / domain rule violations / failures.
    private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiErrorBody>(JsonOptions, cancellationToken);

            if (body?.Errors is { Length: > 0 })
            {
                return string.Join(" ", body.Errors);
            }

            if (!string.IsNullOrWhiteSpace(body?.Error))
            {
                return body.Error;
            }
        }
        catch (JsonException)
        {
            // Fall through to the generic message below.
        }

        return $"Request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}).";
    }

    private sealed class ApiErrorBody
    {
        public string? Error { get; set; }
        public string[]? Errors { get; set; }
    }
}
