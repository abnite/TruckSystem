using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class SettingsService : ISettingsService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public SettingsService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    // Units
    public async Task<IEnumerable<UnitDto>> GetAllUnitsAsync(CancellationToken ct = default) =>
        await _context.Units.Where(u => !u.IsDeleted)
            .Select(u => new UnitDto(u.UnitId, u.UnitName, u.UnitFreeDays, u.EntryType, u.IsDeleted))
            .OrderBy(u => u.UnitName).ToListAsync(ct);

    public async Task<UnitDto?> GetUnitByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Units.Where(u => u.UnitId == id && !u.IsDeleted)
            .Select(u => new UnitDto(u.UnitId, u.UnitName, u.UnitFreeDays, u.EntryType, u.IsDeleted))
            .FirstOrDefaultAsync(ct);

    public async Task<UnitDto> CreateUnitAsync(CreateUnitRequest request, CancellationToken ct = default)
    {
        var unit = new Unit { UnitName = request.UnitName, UnitFreeDays = request.UnitFreeDays, EntryType = request.EntryType };
        _context.Units.Add(unit);
        await _context.SaveChangesAsync(ct);
        return (await GetUnitByIdAsync(unit.UnitId, ct))!;
    }

    public async Task<UnitDto> UpdateUnitAsync(UpdateUnitRequest request, CancellationToken ct = default)
    {
        var unit = await _context.Units.FindAsync(new object[] { request.UnitId }, ct)
            ?? throw new KeyNotFoundException($"Unit {request.UnitId} not found.");
        unit.UnitName = request.UnitName;
        unit.UnitFreeDays = request.UnitFreeDays;
        unit.EntryType = request.EntryType;
        await _context.SaveChangesAsync(ct);
        return (await GetUnitByIdAsync(unit.UnitId, ct))!;
    }

    public async Task DeleteUnitAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var unit = await _context.Units.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Unit {id} not found.");
        unit.IsDeleted = true;
        unit.DateDeleted = DateTime.UtcNow;
        unit.DeletedBy = _currentUser.UserName;
        unit.DeleteReason = deleteReason;
        await _context.SaveChangesAsync(ct);
    }

    // Countries
    public async Task<IEnumerable<CountryDto>> GetAllCountriesAsync(CancellationToken ct = default) =>
        await _context.Countries.Where(c => !c.IsDeleted)
            .Select(c => new CountryDto(c.CountryId, c.CountryName))
            .OrderBy(c => c.CountryName).ToListAsync(ct);

    public async Task<CountryDto?> GetCountryByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Countries.Where(c => c.CountryId == id && !c.IsDeleted)
            .Select(c => new CountryDto(c.CountryId, c.CountryName)).FirstOrDefaultAsync(ct);

    public async Task<CountryDto> CreateCountryAsync(CreateCountryRequest request, CancellationToken ct = default)
    {
        var country = new Country { CountryName = request.CountryName.Trim() };
        _context.Countries.Add(country);
        await _context.SaveChangesAsync(ct);
        return (await GetCountryByIdAsync(country.CountryId, ct))!;
    }

    public async Task<CountryDto> UpdateCountryAsync(UpdateCountryRequest request, CancellationToken ct = default)
    {
        var country = await _context.Countries.FindAsync(new object[] { request.CountryId }, ct)
            ?? throw new KeyNotFoundException($"Country {request.CountryId} not found.");
        country.CountryName = request.CountryName.Trim();
        await _context.SaveChangesAsync(ct);
        return (await GetCountryByIdAsync(country.CountryId, ct))!;
    }

    public async Task DeleteCountryAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var country = await _context.Countries.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Country {id} not found.");
        country.IsDeleted = true;
        country.DateDeleted = DateTime.UtcNow;
        country.DeletedBy = _currentUser.UserName;
        country.DeleteReason = deleteReason;
        await _context.SaveChangesAsync(ct);
    }

    // Public Holidays
    public async Task<IEnumerable<PublicHolidayDto>> GetPublicHolidaysAsync(int? year, CancellationToken ct = default)
    {
        var query = _context.PublicHolidays.Where(h => !h.IsDeleted);
        if (year.HasValue) query = query.Where(h => h.HolidayDate.Year == year.Value);
        return await query
            .Select(h => new PublicHolidayDto(h.PublicHolidayId, h.HolidayDate, h.Description))
            .OrderBy(h => h.HolidayDate).ToListAsync(ct);
    }

    public async Task<PublicHolidayDto> CreatePublicHolidayAsync(CreatePublicHolidayRequest request, CancellationToken ct = default)
    {
        var holiday = new PublicHoliday { HolidayDate = request.HolidayDate, Description = request.Description };
        _context.PublicHolidays.Add(holiday);
        await _context.SaveChangesAsync(ct);
        return new PublicHolidayDto(holiday.PublicHolidayId, holiday.HolidayDate, holiday.Description);
    }

    public async Task<PublicHolidayDto> UpdatePublicHolidayAsync(UpdatePublicHolidayRequest request, CancellationToken ct = default)
    {
        var holiday = await _context.PublicHolidays.FindAsync(new object[] { request.PublicHolidayId }, ct)
            ?? throw new KeyNotFoundException($"PublicHoliday {request.PublicHolidayId} not found.");
        holiday.HolidayDate = request.HolidayDate;
        holiday.Description = request.Description;
        await _context.SaveChangesAsync(ct);
        return new PublicHolidayDto(holiday.PublicHolidayId, holiday.HolidayDate, holiday.Description);
    }

    public async Task DeletePublicHolidayAsync(int id, CancellationToken ct = default)
    {
        var holiday = await _context.PublicHolidays.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"PublicHoliday {id} not found.");
        holiday.IsDeleted = true;
        holiday.DateDeleted = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
    }
}
