using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface ITruckService
{
    Task<PagedResult<TruckRegisterDto>> GetTruckRegistersAsync(TruckRegisterListRequest request, CancellationToken ct = default);
    Task<TruckRegisterDto?> GetTruckRegisterByIdAsync(int id, CancellationToken ct = default);
    Task<TruckRegisterDto?> GetTruckRegisterByTruckNoAsync(string truckNo, CancellationToken ct = default);
    Task<TruckRegisterDto> CreateTruckRegisterAsync(CreateTruckRegisterRequest request, CancellationToken ct = default);
    Task<TruckRegisterDto> UpdateTruckRegisterAsync(UpdateTruckRegisterRequest request, CancellationToken ct = default);
    Task DeleteTruckRegisterAsync(int id, string deleteReason, CancellationToken ct = default);

    Task<PagedResult<TruckEntryDto>> GetTruckEntriesAsync(TruckEntryListRequest request, CancellationToken ct = default);
    Task<TruckEntryDto?> GetTruckEntryByIdAsync(int id, CancellationToken ct = default);
    Task<TruckEntryDto> CreateTruckEntryAsync(CreateTruckEntryRequest request, CancellationToken ct = default);
    Task<TruckEntryDto> UpdateTruckEntryAsync(UpdateTruckEntryRequest request, CancellationToken ct = default);
    Task<TruckEntryDto> ChangeDriverAsync(ChangeDriverRequest request, CancellationToken ct = default);
    Task DeleteTruckEntryAsync(int id, string deleteReason, CancellationToken ct = default);

    Task<TruckEntryDaysSummaryDto> GetDaysSummaryAsync(int truckEntryId, CancellationToken ct = default);
}
