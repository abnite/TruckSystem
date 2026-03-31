using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Interchanges;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class InterchangesController : ApiBaseController
{
    public InterchangesController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetInterchanges([FromQuery] InterchangeListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Interchanges.GetInterchangesAsync(request, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Interchanges.GetInterchangeByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Interchange {id} not found.") : OkResponse(result);
    }

    [HttpGet("by-entry/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByEntry(int truckEntryId, CancellationToken ct)
    {
        var result = await UnitOfWork.Interchanges.GetInterchangeByEntryIdAsync(truckEntryId, ct);
        return result is null ? NotFoundResponse("No interchange for this truck entry.") : OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageInterchanges")]
    public async Task<IActionResult> Create([FromBody] CreateInterchangeRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Interchanges.CreateInterchangeAsync(request, ct), "Interchange created.");

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> Delete(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Interchanges.DeleteInterchangeAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    [HttpGet("generate-number/{truckEntryId:int}")]
    [Authorize(Policy = "CanManageInterchanges")]
    public async Task<IActionResult> GenerateInterchangeNumber(int truckEntryId, CancellationToken ct)
        => OkResponse(await UnitOfWork.Interchanges.GenerateInterchangeNumberAsync(truckEntryId, ct));

    // Transfer Notes
    [HttpGet("transfer-notes")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTransferNotes([FromQuery] InterchangeListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Interchanges.GetTransferNotesAsync(request, ct));

    [HttpGet("transfer-notes/{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetTransferNoteById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Interchanges.GetTransferNoteByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"TransferNote {id} not found.") : OkResponse(result);
    }

    [HttpPost("transfer-notes")]
    [Authorize(Policy = "CanManageInterchanges")]
    public async Task<IActionResult> CreateTransferNote([FromBody] CreateTransferNoteRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Interchanges.CreateTransferNoteAsync(request, ct), "Transfer note created.");
}
