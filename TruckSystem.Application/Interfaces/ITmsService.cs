using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.DTO.Containers;
using TruckSystem.Application.DTO.Interchanges;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Application.Interfaces;

public interface ITmsService
{
    // Truck Register
    Task<PagedResult<TmsTruckRegisterDto>> GetTmsTrucksAsync(TmsTruckListRequest request, CancellationToken ct = default);
    Task<TmsTruckRegisterDto?> GetTmsTruckByIdAsync(Guid id, CancellationToken ct = default);
    Task<TmsTruckRegisterDto> CreateTmsTruckAsync(CreateTmsTruckRequest request, CancellationToken ct = default);
    Task<TmsTruckRegisterDto> UpdateTmsTruckAsync(UpdateTmsTruckRequest request, CancellationToken ct = default);
    Task DeleteTmsTruckAsync(Guid id, string deleteReason, CancellationToken ct = default);

    // Driver Register
    Task<PagedResult<TmsDriverDto>> GetTmsDriversAsync(TmsTruckListRequest request, CancellationToken ct = default);
    Task<TmsDriverDto?> GetTmsDriverByIdAsync(Guid id, CancellationToken ct = default);
    Task<TmsDriverDto> CreateTmsDriverAsync(CreateTmsDriverRequest request, CancellationToken ct = default);
    Task<TmsDriverDto> UpdateTmsDriverAsync(UpdateTmsDriverRequest request, CancellationToken ct = default);
    Task DeleteTmsDriverAsync(Guid id, string deleteReason, CancellationToken ct = default);

    // Truck Entries
    Task<PagedResult<TmsTruckEntryDto>> GetTmsTruckEntriesAsync(TmsTruckEntryListRequest request, CancellationToken ct = default);
    Task<TmsTruckEntryDto?> GetTmsTruckEntryByIdAsync(Guid id, CancellationToken ct = default);
    Task<TmsTruckEntryDto> CreateTmsTruckEntryAsync(CreateTmsTruckEntryRequest request, CancellationToken ct = default);
    Task UpdateTmsTruckEntryStatusAsync(Guid id, TruckStatus status, CancellationToken ct = default);
}
