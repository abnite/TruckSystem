namespace TruckSystem.Application.DTO.AccessControl;

public record ComponentDto(
    int ComponentId,
    string Code,
    string Name,
    string? Description,
    string? Route,
    bool IsActive,
    int SortOrder);

public record ComponentSummaryDto(int ComponentId, string Code, string Name, string? Route);

public record CreateComponentRequest(
    string Code,
    string Name,
    string? Description,
    string? Route,
    int SortOrder = 0);

public record UpdateComponentRequest(
    int ComponentId,
    string Code,
    string Name,
    string? Description,
    string? Route,
    bool IsActive,
    int SortOrder);
