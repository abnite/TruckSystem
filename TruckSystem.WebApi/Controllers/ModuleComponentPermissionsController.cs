using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class ModuleComponentPermissionsController : ApiBaseController
{
    public ModuleComponentPermissionsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        [FromQuery] int? moduleId = null, [FromQuery] int? componentId = null,
        CancellationToken ct = default)
        => OkResponse(await UnitOfWork.ModuleComponentPermissions.GetModuleComponentPermissionsAsync(pageNumber, pageSize, moduleId, componentId, ct));

    [HttpGet("by-module/{moduleId:int}")]
    public async Task<IActionResult> GetByModule(int moduleId, CancellationToken ct)
        => OkResponse(await UnitOfWork.ModuleComponentPermissions.GetEffectivePermissionsForModuleAsync(moduleId, ct));

    [HttpGet("effective-access")]
    public async Task<IActionResult> GetEffectiveAccess(CancellationToken ct)
        => OkResponse(await UnitOfWork.ModuleComponentPermissions.GetAllEffectiveAccessAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModuleComponentPermissionRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.ModuleComponentPermissions.CreateAsync(request, ct), "ModuleComponentPermission created.");

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkCreate([FromBody] BulkCreateModuleComponentPermissionsRequest request, CancellationToken ct)
    {
        await UnitOfWork.ModuleComponentPermissions.BulkCreateAsync(request, ct);
        return OkResponse<object>(null!, "Access rules bulk-created.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await UnitOfWork.ModuleComponentPermissions.DeleteAsync(id, ct);
        return NoContentResponse();
    }
}
