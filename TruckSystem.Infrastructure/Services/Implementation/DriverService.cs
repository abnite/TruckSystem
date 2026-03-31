using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Settings;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class DriverService : IDriverService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DriverService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<DriverDto>> GetDriversAsync(DriverListRequest request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var query = _context.Drivers.Include(d => d.Country).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(d => (d.FirstName + " " + d.LastName).Contains(request.SearchTerm)
                || d.LicenseNo.Contains(request.SearchTerm));
        if (request.CountryId.HasValue)
            query = query.Where(d => d.CountryId == request.CountryId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(d => d.LastName).ThenBy(d => d.FirstName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new DriverDto(
                d.DriverId, d.FirstName, d.LastName,
                d.FirstName + " " + d.LastName,
                d.LicenseNo, d.LicenseExpireDate,
                d.CountryId, d.Country != null ? d.Country.CountryName : "",
                d.LicenseExpireDate < now))
            .ToListAsync(ct);

        return new PagedResult<DriverDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<IEnumerable<DriverDto>> GetAllDriversAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Drivers
            .Include(d => d.Country)
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.LastName).ThenBy(d => d.FirstName)
            .Select(d => new DriverDto(
                d.DriverId, d.FirstName, d.LastName,
                d.FirstName + " " + d.LastName,
                d.LicenseNo, d.LicenseExpireDate,
                d.CountryId, d.Country != null ? d.Country.CountryName : "",
                d.LicenseExpireDate < now))
            .ToListAsync(ct);
    }

    public async Task<DriverDto?> GetDriverByIdAsync(int id, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Drivers
            .Include(d => d.Country)
            .Where(d => d.DriverId == id && !d.IsDeleted)
            .Select(d => new DriverDto(
                d.DriverId, d.FirstName, d.LastName,
                d.FirstName + " " + d.LastName,
                d.LicenseNo, d.LicenseExpireDate,
                d.CountryId, d.Country != null ? d.Country.CountryName : "",
                d.LicenseExpireDate < now))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<DriverDto> CreateDriverAsync(CreateDriverRequest request, CancellationToken ct = default)
    {
        var driver = new Driver
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            LicenseNo = request.LicenseNo.Trim(),
            LicenseExpireDate = request.LicenseExpireDate,
            CountryId = request.CountryId
        };
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync(ct);
        return (await GetDriverByIdAsync(driver.DriverId, ct))!;
    }

    public async Task<DriverDto> UpdateDriverAsync(UpdateDriverRequest request, CancellationToken ct = default)
    {
        var driver = await _context.Drivers.FindAsync(new object[] { request.DriverId }, ct)
            ?? throw new KeyNotFoundException($"Driver {request.DriverId} not found.");

        driver.FirstName = request.FirstName.Trim();
        driver.LastName = request.LastName.Trim();
        driver.LicenseNo = request.LicenseNo.Trim();
        driver.LicenseExpireDate = request.LicenseExpireDate;
        driver.CountryId = request.CountryId;

        await _context.SaveChangesAsync(ct);
        return (await GetDriverByIdAsync(driver.DriverId, ct))!;
    }

    public async Task DeleteDriverAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var driver = await _context.Drivers.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Driver {id} not found.");

        driver.IsDeleted = true;
        driver.DateDeleted = DateTime.UtcNow;
        driver.DeletedBy = _currentUser.UserName;
        driver.DeleteReason = deleteReason;

        await _context.SaveChangesAsync(ct);
    }
}
