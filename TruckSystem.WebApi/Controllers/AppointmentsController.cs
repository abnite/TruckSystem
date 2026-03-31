using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Appointments;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class AppointmentsController : ApiBaseController
{
    public AppointmentsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet("slots")]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> GetAvailableSlots([FromQuery] SlotAvailabilityRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Appointments.GetAvailableSlotsAsync(request, ct));

    [HttpGet]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> GetAppointments([FromQuery] AppointmentListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Appointments.GetAppointmentsAsync(request, ct));

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await UnitOfWork.Appointments.GetAppointmentByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Appointment {id} not found.") : OkResponse(result);
    }

    [HttpGet("by-reference/{reference}")]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> GetByReference(string reference, CancellationToken ct)
    {
        var result = await UnitOfWork.Appointments.GetAppointmentByReferenceAsync(reference, ct);
        return result is null ? NotFoundResponse($"Appointment '{reference}' not found.") : OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Appointments.CreateAppointmentAsync(request, ct), "Appointment booked.");

    [HttpPut("status")]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateAppointmentStatusRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Appointments.UpdateAppointmentStatusAsync(request, ct), "Status updated.");

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Policy = "CanManageAppointments")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] string cancellationReason, CancellationToken ct)
    {
        await UnitOfWork.Appointments.CancelAppointmentAsync(id, cancellationReason, ct);
        return OkResponse<object>(null!, "Appointment cancelled.");
    }

    [HttpGet("slot-configuration")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> GetSlotConfig(CancellationToken ct)
    {
        var result = await UnitOfWork.Appointments.GetSlotConfigurationAsync(ct);
        return result is null ? NotFoundResponse("Slot configuration not found.") : OkResponse(result);
    }

    [HttpPut("slot-configuration")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> UpdateSlotConfig([FromBody] UpdateSlotConfigurationRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Appointments.UpdateSlotConfigurationAsync(request, ct), "Slot configuration updated.");

    [HttpPost("slots/generate")]
    [Authorize(Policy = "CanManageSettings")]
    public async Task<IActionResult> GenerateSlots(CancellationToken ct)
    {
        await UnitOfWork.Appointments.EnsureFutureSlotsExistAsync(ct);
        return OkResponse<object>(null!, "Slots generated.");
    }
}
