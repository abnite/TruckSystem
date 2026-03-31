namespace TruckSystem.Application.Identity;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    string? Email { get; }
    int? UnitId { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    bool HasPermission(string permissionCode);
}
