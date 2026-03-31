namespace TruckSystem.Application.DTO.Containers;

public record ContainerDetailDto(
    int ContainerId,
    string ContainerNo,
    string Size,
    DateTime DateArrival,
    int UnitId,
    string UnitName,
    bool IsDeleted,
    DateTime DateCreated);

public record CreateContainerDetailRequest(
    string ContainerNo,
    string Size,
    DateTime DateArrival,
    int UnitId,
    string? ConId);

public record UpdateContainerDetailRequest(
    int ContainerId,
    string ContainerNo,
    string Size,
    DateTime DateArrival);

public record ContainerListRequest(
    string? ContainerNo,
    string? Size,
    int? UnitId,
    DateTime? DateFrom,
    DateTime? DateTo,
    int PageNumber = 1,
    int PageSize = 20);
