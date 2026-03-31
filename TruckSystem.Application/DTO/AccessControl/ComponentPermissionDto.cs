namespace TruckSystem.Application.DTO.AccessControl;

public record ComponentPermissionDto(
    int ComponentPermissionId,
    int ComponentId,
    string ComponentName,
    string ComponentCode,
    int PermissionId,
    string PermissionName,
    string PermissionCode,
    bool IsActive);

public record AssignPermissionToComponentRequest(
    int ComponentId,
    int PermissionId);

public record BulkAssignPermissionsRequest(
    int ComponentId,
    IEnumerable<int> PermissionIds);
