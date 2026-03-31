using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.DTO.Reports;

public record TruckEntryReportRequest(
    int? UnitId,
    DateTime DateFrom,
    DateTime DateTo,
    string? TruckNo,
    TruckStatus? Status,
    int PageNumber = 1,
    int PageSize = 50);

public record TruckEntryReportDto(
    int TruckEntryId,
    string TruckNo,
    string DriverName,
    string UnitName,
    DateTime DateArrival,
    TruckStatus Status,
    string LoadingType,
    int DaysSpent,
    int PayableDays,
    decimal OutstandingAmount);

public record ExitedTruckReportRequest(
    int? UnitId,
    DateTime DateFrom,
    DateTime DateTo,
    string? TruckNo,
    int PageNumber = 1,
    int PageSize = 50);

public record ExitedTruckReportDto(
    int TruckEntryId,
    string TruckNo,
    string DriverName,
    string UnitName,
    DateTime DateArrival,
    DateTime DateExit,
    string? WayBillNo,
    string? InterchangeNo,
    int DaysSpent,
    decimal TotalPaid);

public record WaiverReportRequest(
    int? UnitId,
    DateTime DateFrom,
    DateTime DateTo,
    string? TruckNo,
    int PageNumber = 1,
    int PageSize = 50);

public record DashboardSummaryDto(
    int TrucksInTerminal,
    int TrucksExitedToday,
    int TrucksArrivedToday,
    int PendingWaivers,
    int ContainersLoaded,
    int ActiveAppointments,
    IEnumerable<MonthlyCountDto> MonthlyArrivals,
    IEnumerable<MonthlyCountDto> MonthlyExits);

public record MonthlyCountDto(int Year, int Month, string MonthName, int Count);

public record TmsReportRequest(
    int? UnitId,
    DateTime DateFrom,
    DateTime DateTo,
    string? TruckNo,
    TruckStatus? Status,
    int PageNumber = 1,
    int PageSize = 50);
