using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IPermissionService
{
    Task<PagedResult<PermissionDto>> GetPermissionsAsync(int pageNumber, int pageSize, string? search, CancellationToken ct = default);
    Task<IEnumerable<PermissionDto>> GetAllActivePermissionsAsync(CancellationToken ct = default);
    Task<PermissionDto?> GetPermissionByIdAsync(int id, CancellationToken ct = default);
    Task<PermissionDto> CreatePermissionAsync(CreatePermissionRequest request, CancellationToken ct = default);
    Task<PermissionDto> UpdatePermissionAsync(UpdatePermissionRequest request, CancellationToken ct = default);
    Task DeletePermissionAsync(int id, CancellationToken ct = default);
}
