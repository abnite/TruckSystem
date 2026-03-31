using TruckSystem.Application.DTO.Appointments;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<SlotDto>> GetAvailableSlotsAsync(SlotAvailabilityRequest request, CancellationToken ct = default);
    Task<PagedResult<AppointmentDto>> GetAppointmentsAsync(AppointmentListRequest request, CancellationToken ct = default);
    Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken ct = default);
    Task<AppointmentDto?> GetAppointmentByReferenceAsync(string referenceNumber, CancellationToken ct = default);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct = default);
    Task<AppointmentDto> UpdateAppointmentStatusAsync(UpdateAppointmentStatusRequest request, CancellationToken ct = default);
    Task CancelAppointmentAsync(Guid id, string cancellationReason, CancellationToken ct = default);

    Task<SlotConfigurationDto?> GetSlotConfigurationAsync(CancellationToken ct = default);
    Task<SlotConfigurationDto> UpdateSlotConfigurationAsync(UpdateSlotConfigurationRequest request, CancellationToken ct = default);
    Task EnsureFutureSlotsExistAsync(CancellationToken ct = default);
}
