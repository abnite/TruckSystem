using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.DTO.Trucks;

public record TruckEntryDto(
    int TruckEntryId,
    int TruckRegisterId,
    string TruckNo,
    int DriverId,
    string DriverName,
    int UnitId,
    string UnitName,
    DateTime DateArrival,
    LoadingType LoadingType,
    bool LoadStatus,
    TruckStatus Status,
    string? InterchangeNo,
    DateTime DateCreated,
    string? CreatedBy);

public record CreateTruckEntryRequest(
    int TruckRegisterId,
    int DriverId,
    int UnitId,
    DateTime DateArrival,
    LoadingType LoadingType,
    bool LoadStatus);

public record UpdateTruckEntryRequest(
    int TruckEntryId,
    int DriverId,
    DateTime DateArrival,
    LoadingType LoadingType,
    bool LoadStatus);

public record TruckEntryListRequest(
    string? TruckNo,
    string? DriverName,
    int? UnitId,
    TruckStatus? Status,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);

public record ChangeDriverRequest(int TruckEntryId, int NewDriverId);

public record TruckEntryDaysSummaryDto(
    int TruckEntryId,
    string TruckNo,
    DateTime DateArrival,
    int DaysSpent,
    int PayableDays,
    int DaysPaid,
    int RemainingPayableDays,
    decimal OutstandingAmount);
