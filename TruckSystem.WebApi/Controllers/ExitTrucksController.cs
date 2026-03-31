using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class ExitTrucksController : ApiBaseController
{
    public ExitTrucksController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetExitedTrucks([FromQuery] ExitTruckListRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.ExitTrucks.GetExitedTrucksAsync(request, ct);
        return OkResponse(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.ExitTrucks.GetExitTruckByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"ExitTruck {id} not found.") : OkResponse(result);
    }

    [HttpGet("by-entry/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByEntryId(int truckEntryId, CancellationToken ct)
    {
        var result = await UnitOfWork.ExitTrucks.GetExitTruckByEntryIdAsync(truckEntryId, ct);
        return result is null ? NotFoundResponse("No exit record found for this truck entry.") : OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanExitTruck")]
    public async Task<IActionResult> ProcessExit([FromBody] CreateExitTruckRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.ExitTrucks.ProcessExitAsync(request, ct);
        return CreatedResponse(result, "Truck exit processed successfully.");
    }
}
