namespace TruckSystem.Application.DTO.Waivers;

public record WaiverDto(
    int WaiverId,
    int TruckEntryId,
    string TruckNo,
    int WaitingId,
    int UnitId,
    string UnitName,
    int WaivedDays,
    string? Reason,
    DateTime DateCreated,
    string? CreatedBy);

public record CreateWaiverRequest(
    int TruckEntryId,
    int WaitingId,
    int WaivedDays,
    string? Reason);

public record WaiverListRequest(
    string? TruckNo,
    int? UnitId,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);
