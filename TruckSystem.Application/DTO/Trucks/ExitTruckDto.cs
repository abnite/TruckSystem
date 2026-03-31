namespace TruckSystem.Application.DTO.Trucks;

public record ExitTruckDto(
    int ExitTruckId,
    int TruckEntryId,
    string TruckNo,
    DateTime DateExit,
    string? WayBillNo,
    string? InterchangeNo,
    string? ReleaseInstruction,
    string? ContainerCondition,
    bool Status);

public record CreateExitTruckRequest(
    int TruckEntryId,
    DateTime DateExit,
    string? WayBillNo,
    string? ReleaseInstruction,
    string? ContainerCondition);

public record ExitTruckListRequest(
    string? TruckNo,
    int? UnitId,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);
