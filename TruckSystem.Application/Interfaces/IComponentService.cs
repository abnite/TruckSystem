using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IComponentService
{
    Task<PagedResult<ComponentDto>> GetComponentsAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default);
    Task<IEnumerable<ComponentDto>> GetAllActiveComponentsAsync(CancellationToken ct = default);
    Task<ComponentDto?> GetComponentByIdAsync(int id, CancellationToken ct = default);
    Task<ComponentDto> CreateComponentAsync(CreateComponentRequest request, CancellationToken ct = default);
    Task<ComponentDto> UpdateComponentAsync(UpdateComponentRequest request, CancellationToken ct = default);
    Task DeleteComponentAsync(int id, CancellationToken ct = default);
}
