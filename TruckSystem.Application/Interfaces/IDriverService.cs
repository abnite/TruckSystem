using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IDriverService
{
    Task<PagedResult<DriverDto>> GetDriversAsync(DriverListRequest request, CancellationToken ct = default);
    Task<IEnumerable<DriverDto>> GetAllDriversAsync(CancellationToken ct = default);
    Task<DriverDto?> GetDriverByIdAsync(int id, CancellationToken ct = default);
    Task<DriverDto> CreateDriverAsync(CreateDriverRequest request, CancellationToken ct = default);
    Task<DriverDto> UpdateDriverAsync(UpdateDriverRequest request, CancellationToken ct = default);
    Task DeleteDriverAsync(int id, string deleteReason, CancellationToken ct = default);
}
