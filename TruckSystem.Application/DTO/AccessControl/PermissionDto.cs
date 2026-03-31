namespace TruckSystem.Application.DTO.AccessControl;

public record PermissionDto(
    int PermissionId,
    string Code,
    string Name,
    string? Description,
    bool IsActive);

public record CreatePermissionRequest(
    string Code,
    string Name,
    string? Description);

public record UpdatePermissionRequest(
    int PermissionId,
    string Code,
    string Name,
    string? Description,
    bool IsActive);
