using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Waivers;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class WaiversController : ApiBaseController
{
    public WaiversController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetWaivers([FromQuery] WaiverListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Waivers.GetWaiversAsync(request, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Waivers.GetWaiverByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Waiver {id} not found.") : OkResponse(result);
    }

    [HttpGet("by-entry/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByTruckEntry(int truckEntryId, CancellationToken ct)
        => OkResponse(await UnitOfWork.Waivers.GetWaiversForTruckEntryAsync(truckEntryId, ct));

    [HttpPost]
    [Authorize(Policy = "CanManageWaivers")]
    public async Task<IActionResult> Create([FromBody] CreateWaiverRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Waivers.CreateWaiverAsync(request, ct), "Waiver created.");

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> Delete(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Waivers.DeleteWaiverAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    [HttpGet("waiting-area/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetWaitingArea(int truckEntryId, CancellationToken ct)
    {
        var result = await UnitOfWork.WaitingAreas.GetActiveWaitingAreaAsync(truckEntryId, ct);
        return result is null ? NotFoundResponse("No active waiting area for this truck entry.") : OkResponse(result);
    }

    [HttpGet("days-calculation/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> CalculateDays(int truckEntryId, CancellationToken ct)
        => OkResponse(await UnitOfWork.WaitingAreas.CalculateDaysAsync(truckEntryId, ct));
}
