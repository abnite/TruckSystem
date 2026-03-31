using TruckSystem.Application.DTO.AccessControl;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IComponentPermissionService
{
    Task<PagedResult<ComponentPermissionDto>> GetComponentPermissionsAsync(int pageNumber, int pageSize, int? componentId, CancellationToken ct = default);
    Task<IEnumerable<ComponentPermissionDto>> GetPermissionsForComponentAsync(int componentId, CancellationToken ct = default);
    Task<ComponentPermissionDto> AssignPermissionToComponentAsync(AssignPermissionToComponentRequest request, CancellationToken ct = default);
    Task BulkAssignPermissionsAsync(BulkAssignPermissionsRequest request, CancellationToken ct = default);
    Task RemovePermissionFromComponentAsync(int componentPermissionId, CancellationToken ct = default);
}
