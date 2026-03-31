using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class ModuleComponentsController : ApiBaseController
{
    public ModuleComponentsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] int? moduleId = null, CancellationToken ct = default)
        => OkResponse(await UnitOfWork.ModuleComponents.GetModuleComponentsAsync(pageNumber, pageSize, moduleId, ct));

    [HttpGet("by-module/{moduleId:int}")]
    public async Task<IActionResult> GetByModule(int moduleId, CancellationToken ct)
        => OkResponse(await UnitOfWork.ModuleComponents.GetComponentsForModuleAsync(moduleId, ct));

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] AssignComponentToModuleRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.ModuleComponents.AssignComponentToModuleAsync(request, ct), "Component assigned to module.");

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkAssign([FromBody] BulkAssignComponentsRequest request, CancellationToken ct)
    {
        await UnitOfWork.ModuleComponents.BulkAssignComponentsAsync(request, ct);
        return OkResponse<object>(null!, "Components bulk-assigned.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken ct)
    {
        await UnitOfWork.ModuleComponents.RemoveComponentFromModuleAsync(id, ct);
        return NoContentResponse();
    }
}
