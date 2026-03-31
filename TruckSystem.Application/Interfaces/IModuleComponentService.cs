using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IModuleComponentService
{
    Task<PagedResult<ModuleComponentDto>> GetModuleComponentsAsync(int pageNumber, int pageSize, int? moduleId, CancellationToken ct = default);
    Task<IEnumerable<ModuleComponentDto>> GetComponentsForModuleAsync(int moduleId, CancellationToken ct = default);
    Task<ModuleComponentDto> AssignComponentToModuleAsync(AssignComponentToModuleRequest request, CancellationToken ct = default);
    Task BulkAssignComponentsAsync(BulkAssignComponentsRequest request, CancellationToken ct = default);
    Task RemoveComponentFromModuleAsync(int moduleComponentId, CancellationToken ct = default);
}
