using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IExitTruckService
{
    Task<PagedResult<ExitTruckDto>> GetExitedTrucksAsync(ExitTruckListRequest request, CancellationToken ct = default);
    Task<ExitTruckDto?> GetExitTruckByIdAsync(int id, CancellationToken ct = default);
    Task<ExitTruckDto?> GetExitTruckByEntryIdAsync(int truckEntryId, CancellationToken ct = default);
    Task<ExitTruckDto> ProcessExitAsync(CreateExitTruckRequest request, CancellationToken ct = default);
}
