using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface ISettingsService
{
    // Units
    Task<IEnumerable<UnitDto>> GetAllUnitsAsync(CancellationToken ct = default);
    Task<UnitDto?> GetUnitByIdAsync(int id, CancellationToken ct = default);
    Task<UnitDto> CreateUnitAsync(CreateUnitRequest request, CancellationToken ct = default);
    Task<UnitDto> UpdateUnitAsync(UpdateUnitRequest request, CancellationToken ct = default);
    Task DeleteUnitAsync(int id, string deleteReason, CancellationToken ct = default);

    // Countries
    Task<IEnumerable<CountryDto>> GetAllCountriesAsync(CancellationToken ct = default);
    Task<CountryDto?> GetCountryByIdAsync(int id, CancellationToken ct = default);
    Task<CountryDto> CreateCountryAsync(CreateCountryRequest request, CancellationToken ct = default);
    Task<CountryDto> UpdateCountryAsync(UpdateCountryRequest request, CancellationToken ct = default);
    Task DeleteCountryAsync(int id, string deleteReason, CancellationToken ct = default);

    // Public Holidays
    Task<IEnumerable<PublicHolidayDto>> GetPublicHolidaysAsync(int? year, CancellationToken ct = default);
    Task<PublicHolidayDto> CreatePublicHolidayAsync(CreatePublicHolidayRequest request, CancellationToken ct = default);
    Task<PublicHolidayDto> UpdatePublicHolidayAsync(UpdatePublicHolidayRequest request, CancellationToken ct = default);
    Task DeletePublicHolidayAsync(int id, CancellationToken ct = default);
}
