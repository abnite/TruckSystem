using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IModuleService
{
    Task<PagedResult<ModuleDto>> GetModulesAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default);
    Task<IEnumerable<ModuleDto>> GetAllActiveModulesAsync(CancellationToken ct = default);
    Task<ModuleDto?> GetModuleByIdAsync(int id, CancellationToken ct = default);
    Task<ModuleWithComponentsDto?> GetModuleWithComponentsAsync(int id, CancellationToken ct = default);
    Task<ModuleDto> CreateModuleAsync(CreateModuleRequest request, CancellationToken ct = default);
    Task<ModuleDto> UpdateModuleAsync(UpdateModuleRequest request, CancellationToken ct = default);
    Task DeleteModuleAsync(int id, CancellationToken ct = default);
}
