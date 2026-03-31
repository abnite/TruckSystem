using TruckSystem.Application.DTO.Waivers;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IWaiverService
{
    Task<PagedResult<WaiverDto>> GetWaiversAsync(WaiverListRequest request, CancellationToken ct = default);
    Task<WaiverDto?> GetWaiverByIdAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<WaiverDto>> GetWaiversForTruckEntryAsync(int truckEntryId, CancellationToken ct = default);
    Task<WaiverDto> CreateWaiverAsync(CreateWaiverRequest request, CancellationToken ct = default);
    Task DeleteWaiverAsync(int id, string deleteReason, CancellationToken ct = default);
}
