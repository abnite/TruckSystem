using TruckSystem.Application.DTO.Containers;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IContainerService
{
    Task<PagedResult<ContainerDetailDto>> GetContainersAsync(ContainerListRequest request, CancellationToken ct = default);
    Task<ContainerDetailDto?> GetContainerByIdAsync(int id, CancellationToken ct = default);
    Task<ContainerDetailDto?> GetContainerByNoAsync(string containerNo, CancellationToken ct = default);
    Task<ContainerDetailDto> CreateContainerAsync(CreateContainerDetailRequest request, CancellationToken ct = default);
    Task<ContainerDetailDto> UpdateContainerAsync(UpdateContainerDetailRequest request, CancellationToken ct = default);
    Task DeleteContainerAsync(int id, string deleteReason, CancellationToken ct = default);

    Task<ContainerAssignmentDto> AssignContainerToTruckAsync(CreateContainerAssignmentRequest request, CancellationToken ct = default);
    Task<ContainerAssignmentDto> UpdateAssignmentStatusAsync(UpdateContainerAssignmentStatusRequest request, CancellationToken ct = default);
    Task<IEnumerable<ContainerAssignmentDto>> GetAssignmentsForTruckEntryAsync(int truckEntryId, CancellationToken ct = default);
}
