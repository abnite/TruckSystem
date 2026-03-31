using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.UnitOfWork;
using TruckSystem.Domain.Enums;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class TmsController : ApiBaseController
{
    public TmsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    // ---- TMS Trucks ----

    [HttpGet("trucks")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetTrucks([FromQuery] TmsTruckListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Tms.GetTmsTrucksAsync(request, ct));

    [HttpGet("trucks/{id:guid}")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetTruckById(Guid id, CancellationToken ct)
    {
        var result = await UnitOfWork.Tms.GetTmsTruckByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"TMS Truck {id} not found.") : OkResponse(result);
    }

    [HttpPost("trucks")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> CreateTruck([FromBody] CreateTmsTruckRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Tms.CreateTmsTruckAsync(request, ct), "TMS Truck registered.");

    [HttpPut("trucks")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> UpdateTruck([FromBody] UpdateTmsTruckRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Tms.UpdateTmsTruckAsync(request, ct), "TMS Truck updated.");

    [HttpDelete("trucks/{id:guid}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> DeleteTruck(Guid id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Tms.DeleteTmsTruckAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    // ---- TMS Drivers ----

    [HttpGet("drivers")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetDrivers([FromQuery] TmsTruckListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Tms.GetTmsDriversAsync(request, ct));

    [HttpGet("drivers/{id:guid}")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetDriverById(Guid id, CancellationToken ct)
    {
        var result = await UnitOfWork.Tms.GetTmsDriverByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"TMS Driver {id} not found.") : OkResponse(result);
    }

    [HttpPost("drivers")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> CreateDriver([FromBody] CreateTmsDriverRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Tms.CreateTmsDriverAsync(request, ct), "TMS Driver registered.");

    [HttpPut("drivers")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> UpdateDriver([FromBody] UpdateTmsDriverRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Tms.UpdateTmsDriverAsync(request, ct), "TMS Driver updated.");

    [HttpDelete("drivers/{id:guid}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> DeleteDriver(Guid id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Tms.DeleteTmsDriverAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    // ---- TMS Truck Entries ----

    [HttpGet("entries")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetEntries([FromQuery] TmsTruckEntryListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Tms.GetTmsTruckEntriesAsync(request, ct));

    [HttpGet("entries/{id:guid}")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> GetEntryById(Guid id, CancellationToken ct)
    {
        var result = await UnitOfWork.Tms.GetTmsTruckEntryByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"TMS TruckEntry {id} not found.") : OkResponse(result);
    }

    [HttpPost("entries")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> CreateEntry([FromBody] CreateTmsTruckEntryRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Tms.CreateTmsTruckEntryAsync(request, ct), "TMS Truck entry created.");

    [HttpPut("entries/{id:guid}/status")]
    [Authorize(Policy = "CanManageTms")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] TruckStatus status, CancellationToken ct)
    {
        await UnitOfWork.Tms.UpdateTmsTruckEntryStatusAsync(id, status, ct);
        return OkResponse<object>(null!, "Status updated.");
    }
}
