using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class DriversController : ApiBaseController
{
    public DriversController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetDrivers([FromQuery] DriverListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Drivers.GetDriversAsync(request, ct));

    [HttpGet("all")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => OkResponse(await UnitOfWork.Drivers.GetAllDriversAsync(ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Drivers.GetDriverByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Driver {id} not found.") : OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> Create([FromBody] CreateDriverRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Drivers.CreateDriverAsync(request, ct), "Driver created.");

    [HttpPut]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> Update([FromBody] UpdateDriverRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Drivers.UpdateDriverAsync(request, ct), "Driver updated.");

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> Delete(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Drivers.DeleteDriverAsync(id, deleteReason, ct);
        return NoContentResponse();
    }
}
