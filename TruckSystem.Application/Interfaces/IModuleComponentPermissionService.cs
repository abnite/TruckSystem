using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IModuleComponentPermissionService
{
    Task<PagedResult<ModuleComponentPermissionDto>> GetModuleComponentPermissionsAsync(int pageNumber, int pageSize, int? moduleId, int? componentId, CancellationToken ct = default);
    Task<IEnumerable<ModuleComponentPermissionDto>> GetEffectivePermissionsForModuleAsync(int moduleId, CancellationToken ct = default);
    Task<ModuleComponentPermissionDto> CreateAsync(CreateModuleComponentPermissionRequest request, CancellationToken ct = default);
    Task BulkCreateAsync(BulkCreateModuleComponentPermissionsRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<EffectiveAccessDto>> GetAllEffectiveAccessAsync(CancellationToken ct = default);
}
