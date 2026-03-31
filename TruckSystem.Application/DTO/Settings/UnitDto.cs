namespace TruckSystem.Application.DTO.Settings;

public record UnitDto(int UnitId, string UnitName, int UnitFreeDays, string? EntryType, bool IsDeleted);

public record CreateUnitRequest(
    string UnitName,
    int UnitFreeDays,
    string? EntryType);

public record UpdateUnitRequest(
    int UnitId,
    string UnitName,
    int UnitFreeDays,
    string? EntryType);
