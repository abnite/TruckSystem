using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.DTO.Appointments;

public record SlotDto(
    Guid SlotId,
    DateTime SlotDate,
    TimeSpan StartTime,
    TimeSpan EndTime,
    int MaxTrucks,
    int BookedCount,
    int AvailableCount,
    string TerminalLocation,
    bool IsActive);

public record AppointmentDto(
    Guid Id,
    string ConbisInvoiceId,
    Guid AppointmentSlotId,
    DateTime SlotDate,
    TimeSpan SlotStartTime,
    string TruckLicense,
    string DriverName,
    string AgencyName,
    string AgencyEmail,
    string DriverContact,
    AppointmentStatus Status,
    DateTime? CheckInTime,
    DateTime? CompletionTime,
    string? ReferenceNumber,
    IEnumerable<AppointmentContainerDto> Containers);

public record AppointmentContainerDto(
    Guid Id,
    string ContainerNumber,
    string? ContainerSize,
    string? ContainerType);

public record CreateAppointmentRequest(
    string ConbisInvoiceId,
    Guid AppointmentSlotId,
    string TruckLicense,
    string DriverName,
    string AgencyName,
    string AgencyEmail,
    string DriverContact,
    IEnumerable<AppointmentContainerRequest> Containers);

public record AppointmentContainerRequest(
    string ContainerNumber,
    string? ContainerSize,
    string? ContainerType);

public record UpdateAppointmentStatusRequest(
    Guid AppointmentId,
    AppointmentStatus Status,
    string? CancellationReason);

public record AppointmentListRequest(
    string? TruckLicense,
    string? AgencyName,
    string? TerminalLocation,
    AppointmentStatus? Status,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);

public record SlotAvailabilityRequest(
    DateTime Date,
    string TerminalLocation);

public record SlotConfigurationDto(
    Guid Id,
    TimeSpan DayStartTime,
    TimeSpan DayEndTime,
    int SlotDurationMinutes,
    int MaxTrucksPerSlot,
    int DaysInAdvance,
    bool AutoGenerateEnabled,
    string TerminalLocations);

public record UpdateSlotConfigurationRequest(
    Guid Id,
    TimeSpan DayStartTime,
    TimeSpan DayEndTime,
    int SlotDurationMinutes,
    int MaxTrucksPerSlot,
    int DaysInAdvance,
    bool AutoGenerateEnabled,
    string TerminalLocations);
