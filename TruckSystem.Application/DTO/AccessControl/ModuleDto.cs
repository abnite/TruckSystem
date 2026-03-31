namespace TruckSystem.Application.DTO.AccessControl;

public record ModuleDto(
    int ModuleId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int SortOrder);

public record CreateModuleRequest(
    string Code,
    string Name,
    string? Description,
    int SortOrder = 0);

public record UpdateModuleRequest(
    int ModuleId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int SortOrder);

public record ModuleWithComponentsDto(
    int ModuleId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    IEnumerable<ComponentSummaryDto> Components);
