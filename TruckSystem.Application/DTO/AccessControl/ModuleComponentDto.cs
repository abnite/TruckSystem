namespace TruckSystem.Application.DTO.AccessControl;

public record ModuleComponentDto(
    int ModuleComponentId,
    int ModuleId,
    string ModuleName,
    string ModuleCode,
    int ComponentId,
    string ComponentName,
    string ComponentCode,
    string? ComponentRoute,
    bool IsActive,
    int SortOrder);

public record AssignComponentToModuleRequest(
    int ModuleId,
    int ComponentId,
    int SortOrder = 0);

public record BulkAssignComponentsRequest(
    int ModuleId,
    IEnumerable<int> ComponentIds);
