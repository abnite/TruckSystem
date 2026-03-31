using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.DTO.Containers;

public record ContainerAssignmentDto(
    int AssignmentId,
    int ContainerId,
    string ContainerNo,
    int TruckEntryId,
    string TruckNo,
    ContainerLoadingStatus ContainerLoadingStatus,
    DateTime DateLoaded);

public record CreateContainerAssignmentRequest(
    int ContainerId,
    int TruckEntryId,
    ContainerLoadingStatus ContainerLoadingStatus,
    DateTime DateLoaded);

public record UpdateContainerAssignmentStatusRequest(
    int AssignmentId,
    ContainerLoadingStatus ContainerLoadingStatus);
