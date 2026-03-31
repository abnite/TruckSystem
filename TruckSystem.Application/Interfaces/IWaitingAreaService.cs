using TruckSystem.Application.DTO.Payments;

namespace TruckSystem.Application.Interfaces;

public interface IWaitingAreaService
{
    Task<WaitingAreaDto?> GetActiveWaitingAreaAsync(int truckEntryId, CancellationToken ct = default);
    Task<DaysCalculationDto> CalculateDaysAsync(int truckEntryId, CancellationToken ct = default);
    Task<int> GetPayableNightsAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default);
}
