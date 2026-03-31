using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.UnitOfWork;

namespace TruckSystem.WebApi.Controllers;

[Authorize(Policy = "CanManageAccessControl")]
public class ComponentsController : ApiBaseController
{
    public ComponentsController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

    [HttpGet]
    public async Task<IActionResult> GetComponents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null, CancellationToken ct = default)
        => OkResponse(await UnitOfWork.Components.GetComponentsAsync(pageNumber, pageSize, search, ct));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken ct)
        => OkResponse(await UnitOfWork.Components.GetAllActiveComponentsAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await UnitOfWork.Components.GetComponentByIdAsync(id, ct);
        return result is null ? NotFoundResponse($"Component {id} not found.") : OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateComponentRequest request, CancellationToken ct)
        => CreatedResponse(await UnitOfWork.Components.CreateComponentAsync(request, ct), "Component created.");

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateComponentRequest request, CancellationToken ct)
        => OkResponse(await UnitOfWork.Components.UpdateComponentAsync(request, ct), "Component updated.");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await UnitOfWork.Components.DeleteComponentAsync(id, ct);
        return NoContentResponse();
    }
}
