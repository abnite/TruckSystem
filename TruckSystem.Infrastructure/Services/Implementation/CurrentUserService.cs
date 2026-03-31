using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TruckSystem.Application.Identity;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User?.FindFirstValue("sub");

    public string? UserName => User?.FindFirstValue(ClaimTypes.Name)
                            ?? User?.FindFirstValue("preferred_username");

    public string? Email => User?.FindFirstValue(ClaimTypes.Email)
                         ?? User?.FindFirstValue("email");

    public int? UnitId
    {
        get
        {
            var claim = User?.FindFirstValue("unit_id") ?? User?.FindFirstValue("location");
            return int.TryParse(claim, out var id) ? id : null;
        }
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public IEnumerable<string> Roles =>
        User?.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value)
        ?? Enumerable.Empty<string>();

    public bool HasPermission(string permissionCode) =>
        User?.Claims.Any(c => c.Type == "permission" && c.Value == permissionCode) ?? false;
}
