using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class PermissionsController : ApiBaseController
{
    public PermissionsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetPermissions([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken ct = default)
        => OkResponse(await UnitOfWork.Permissions.GetPermissionsAsync(pageNumber, pageSize, search, ct));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken ct)
        => OkResponse(await UnitOfWork.Permissions.GetAllActivePermissionsAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Permissions.GetPermissionByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Permission {id} not found.") : OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePermissionRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Permissions.CreatePermissionAsync(request, ct), "Permission created.");

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdatePermissionRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Permissions.UpdatePermissionAsync(request, ct), "Permission updated.");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await UnitOfWork.Permissions.DeletePermissionAsync(id, ct);
        return NoContentResponse();
    }
}
