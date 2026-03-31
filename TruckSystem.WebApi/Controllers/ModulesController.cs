using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class ModulesController : ApiBaseController
{
    public ModulesController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetModules([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken ct = default)
        => OkResponse(await UnitOfWork.Modules.GetModulesAsync(pageNumber, pageSize, search, ct));

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveModules(CancellationToken ct)
        => OkResponse(await UnitOfWork.Modules.GetAllActiveModulesAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Modules.GetModuleByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Module {id} not found.") : OkResponse(result);
    }

    [HttpGet("{id:int}/with-components")]
    public async Task<IActionResult> GetWithComponents(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Modules.GetModuleWithComponentsAsync(id, ct);
        return result is null ? NotFoundResponse($"Module {id} not found.") : OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateModuleRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Modules.CreateModuleAsync(request, ct), "Module created.");

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateModuleRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Modules.UpdateModuleAsync(request, ct), "Module updated.");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await UnitOfWork.Modules.DeleteModuleAsync(id, ct);
        return NoContentResponse();
    }
}
