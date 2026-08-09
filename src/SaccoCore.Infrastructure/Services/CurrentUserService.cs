using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SaccoCore.Application.Common.Interfaces;

namespace SaccoCore.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    // The stable subject identifier, not the display name - this value is compared against
    // Loan.SubmittedByUserId for maker-checker segregation, so it must not be spoofable or
    // ambiguous the way a display name could be.
    public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? UserName => _httpContextAccessor.HttpContext?.User?.Identity?.Name;

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
