namespace TruckSystem.Application.DTO.AccessControl;

public record ModuleComponentPermissionDto(
    int ModuleComponentPermissionId,
    int ModuleId,
    string ModuleName,
    string ModuleCode,
    int ComponentId,
    string ComponentName,
    string ComponentCode,
    int PermissionId,
    string PermissionName,
    string PermissionCode,
    bool IsActive);

public record CreateModuleComponentPermissionRequest(
    int ModuleId,
    int ComponentId,
    int PermissionId);

public record BulkCreateModuleComponentPermissionsRequest(
    int ModuleId,
    int ComponentId,
    IEnumerable<int> PermissionIds);

public record EffectiveAccessDto(
    string ModuleCode,
    string ComponentCode,
    string PermissionCode,
    string ModuleName,
    string ComponentName,
    string PermissionName);
