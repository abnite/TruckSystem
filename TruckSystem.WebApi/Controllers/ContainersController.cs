using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.Containers;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize]
public class ContainersController : ApiBaseController
{
    public ContainersController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetContainers([FromQuery] ContainerListRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Containers.GetContainersAsync(request, ct));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Containers.GetContainerByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Container {id} not found.") : OkResponse(result);
    }

    [HttpGet("by-number/{containerNo}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByNumber(string containerNo, CancellationToken ct)
    {
        var result = await UnitOfWork.Containers.GetContainerByNoAsync(containerNo, ct);
        return result is null ? NotFoundResponse($"Container '{containerNo}' not found.") : OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "CanManageContainers")]
    public async Task<IActionResult> Create([FromBody] CreateContainerDetailRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Containers.CreateContainerAsync(request, ct), "Container created.");

    [HttpPut]
    [Authorize(Policy = "CanManageContainers")]
    public async Task<IActionResult> Update([FromBody] UpdateContainerDetailRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Containers.UpdateContainerAsync(request, ct), "Container updated.");

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "CanDeleteTrucks")]
    public async Task<IActionResult> Delete(int id, [FromQuery] string deleteReason, CancellationToken ct)
    {
        await UnitOfWork.Containers.DeleteContainerAsync(id, deleteReason, ct);
        return NoContentResponse();
    }

    [HttpPost("assignments")]
    [Authorize(Policy = "CanManageContainers")]
    public async Task<IActionResult> AssignToTruck([FromBody] CreateContainerAssignmentRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Containers.AssignContainerToTruckAsync(request, ct), "Container assigned.");

    [HttpPut("assignments/status")]
    [Authorize(Policy = "CanManageContainers")]
    public async Task<IActionResult> UpdateAssignmentStatus([FromBody] UpdateContainerAssignmentStatusRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Containers.UpdateAssignmentStatusAsync(request, ct));

    [HttpGet("assignments/by-entry/{truckEntryId:int}")]
    [Authorize(Policy = "CanViewTrucks")]
    public async Task<IActionResult> GetByTruckEntry(int truckEntryId, CancellationToken ct)
        => OkResponse(await UnitOfWork.Containers.GetAssignmentsForTruckEntryAsync(truckEntryId, ct));
}
