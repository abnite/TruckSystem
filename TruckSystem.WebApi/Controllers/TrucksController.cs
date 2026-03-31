using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class TrucksController : ApiBaseController
{
    public TrucksController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    // ---- Truck Register ----

    [HttpGet("register")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTruckRegisters([FromQuery] TruckRegisterListRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.GetTruckRegistersAsync(request, ct);
        return OkResponse(result);
    }

    [HttpGet("register/{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTruckRegisterById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.GetTruckRegisterByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Truck register {id} not found.") : OkResponse(result);
    }

    [HttpPost("register")]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> CreateTruckRegister([FromBody] CreateTruckRegisterRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.CreateTruckRegisterAsync(request, ct);
        return CreatedResponse(result, "Truck registered successfully.");
    }

    [HttpPut("register")]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> UpdateTruckRegister([FromBody] UpdateTruckRegisterRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.UpdateTruckRegisterAsync(request, ct);
        return OkResponse(result, "Truck register updated.");
    }

    [HttpDelete("register/{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> DeleteTruckRegister(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Trucks.DeleteTruckRegisterAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    // ---- Truck Entries ----

    [HttpGet("entries")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTruckEntries([FromQuery] TruckEntryListRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.GetTruckEntriesAsync(request, ct);
        return OkResponse(result);
    }

    [HttpGet("entries/{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTruckEntryById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.GetTruckEntryByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Truck entry {id} not found.") : OkResponse(result);
    }

    [HttpPost("entries")]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> CreateTruckEntry([FromBody] CreateTruckEntryRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.CreateTruckEntryAsync(request, ct);
        return CreatedResponse(result, "Truck entry created.");
    }

    [HttpPut("entries")]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> UpdateTruckEntry([FromBody] UpdateTruckEntryRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.UpdateTruckEntryAsync(request, ct);
        return OkResponse(result, "Truck entry updated.");
    }

    [HttpPut("entries/change-driver")]
    [Authorize(Policy = "CanManageTrucks")]
    public async Task<IActionResult> ChangeDriver([FromBody] ChangeDriverRequest request, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.ChangeDriverAsync(request, ct);
        return OkResponse(result, "Driver changed successfully.");
    }

    [HttpDelete("entries/{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> DeleteTruckEntry(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Trucks.DeleteTruckEntryAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    [HttpGet("entries/{id:int}/days-summary")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetDaysSummary(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Trucks.GetDaysSummaryAsync(id, ct);
        return OkResponse(result);
    }
}
