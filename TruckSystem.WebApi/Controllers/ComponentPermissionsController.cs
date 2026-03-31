using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class ComponentPermissionsController : ApiBaseController
{
    public ComponentPermissionsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] int? componentId = null, CancellationToken ct = default)
        => OkResponse(await UnitOfWork.ComponentPermissions.GetComponentPermissionsAsync(pageNumber, pageSize, componentId, ct));

    [HttpGet("by-component/{componentId:int}")]
    public async Task<IActionResult> GetByComponent(int componentId, CancellationToken ct)
        => OkResponse(await UnitOfWork.ComponentPermissions.GetPermissionsForComponentAsync(componentId, ct));

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] AssignPermissionToComponentRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.ComponentPermissions.AssignPermissionToComponentAsync(request, ct), "Permission assigned to component.");

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkAssign([FromBody] BulkAssignPermissionsRequest request, CancellationToken ct)
    {
        await UnitOfWork.ComponentPermissions.BulkAssignPermissionsAsync(request, ct);
        return OkResponse<object>(null!, "Permissions bulk-assigned.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken ct)
    {
        await UnitOfWork.ComponentPermissions.RemovePermissionFromComponentAsync(id, ct);
        return NoContentResponse();
    }
}
