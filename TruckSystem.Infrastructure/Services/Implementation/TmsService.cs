using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class TmsService : ITmsService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public TmsService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    // ---- TMS Trucks ----
    public async Task<PagedResult<TmsTruckRegisterDto>> GetTmsTrucksAsync(TmsTruckListRequest request, CancellationToken ct = default)
    {
        var query = _context.TmsTruckRegisters.Include(x => x.Country).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(x => x.TruckNo.Contains(request.SearchTerm) || (x.CompanyName != null && x.CompanyName.Contains(request.SearchTerm)));
        if (request.CountryId.HasValue) query = query.Where(x => x.CountryId == request.CountryId.Value);
        if (request.IsAvailable.HasValue) query = query.Where(x => x.IsAvailable == request.IsAvailable.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.TruckNo)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TmsTruckRegisterDto(x.Id, x.TruckNo, x.CountryId,
                x.Country != null ? x.Country.CountryName : "",
                x.AxleType, x.IsAvailable, x.Colour, x.CompanyName, x.TinNumber))
            .ToListAsync(ct);

        return new PagedResult<TmsTruckRegisterDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TmsTruckRegisterDto?> GetTmsTruckByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.TmsTruckRegisters.Include(x => x.Country)
            .Where(x => x.Id == id)
            .Select(x => new TmsTruckRegisterDto(x.Id, x.TruckNo, x.CountryId,
                x.Country != null ? x.Country.CountryName : "",
                x.AxleType, x.IsAvailable, x.Colour, x.CompanyName, x.TinNumber))
            .FirstOrDefaultAsync(ct);

    public async Task<TmsTruckRegisterDto> CreateTmsTruckAsync(CreateTmsTruckRequest request, CancellationToken ct = default)
    {
        var truckNo = request.TruckNo.Trim().ToUpper().Replace(" ", "");
        var existing = await _context.TmsTruckRegisters.AnyAsync(x => x.TruckNo == truckNo, ct);
        if (existing) throw new InvalidOperationException($"TMS Truck '{truckNo}' is already registered.");

        var truck = new TmsTruckRegister
        {
            TruckNo = truckNo, CountryId = request.CountryId,
            AxleType = request.AxleType, Colour = request.Colour,
            CompanyName = request.CompanyName, TinNumber = request.TinNumber
        };
        _context.TmsTruckRegisters.Add(truck);
        await _context.SaveChangesAsync(ct);
        return (await GetTmsTruckByIdAsync(truck.Id, ct))!;
    }

    public async Task<TmsTruckRegisterDto> UpdateTmsTruckAsync(UpdateTmsTruckRequest request, CancellationToken ct = default)
    {
        var truck = await _context.TmsTruckRegisters.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException($"TMS Truck {request.Id} not found.");
        truck.TruckNo = request.TruckNo.Trim().ToUpper().Replace(" ", "");
        truck.CountryId = request.CountryId; truck.AxleType = request.AxleType;
        truck.Colour = request.Colour; truck.IsAvailable = request.IsAvailable;
        truck.CompanyName = request.CompanyName; truck.TinNumber = request.TinNumber;
        await _context.SaveChangesAsync(ct);
        return (await GetTmsTruckByIdAsync(truck.Id, ct))!;
    }

    public async Task DeleteTmsTruckAsync(Guid id, string deleteReason, CancellationToken ct = default)
    {
        var truck = await _context.TmsTruckRegisters.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"TMS Truck {id} not found.");
        truck.IsDeleted = true; truck.DateDeleted = DateTime.UtcNow;
        truck.DeletedBy = _currentUser.UserName; truck.DeleteReason = deleteReason;
        await _context.SaveChangesAsync(ct);
    }

    // ---- TMS Drivers ----
    public async Task<PagedResult<TmsDriverDto>> GetTmsDriversAsync(TmsTruckListRequest request, CancellationToken ct = default)
    {
        var query = _context.TmsDriverRegistrations.Include(x => x.Country).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(x => x.FirstName.Contains(request.SearchTerm) || x.LastName.Contains(request.SearchTerm) || x.LicenseNo.Contains(request.SearchTerm));
        if (request.CountryId.HasValue) query = query.Where(x => x.CountryId == request.CountryId.Value);

        var total = await query.CountAsync(ct);
        var now = DateTime.UtcNow;
        var items = await query
            .OrderBy(x => x.LastName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TmsDriverDto(x.Id, x.FirstName, x.LastName, x.FirstName + " " + x.LastName,
                x.LicenseNo, x.LicenseExpireDate, x.CountryId,
                x.Country != null ? x.Country.CountryName : "",
                x.LicenseExpireDate < now))
            .ToListAsync(ct);

        return new PagedResult<TmsDriverDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TmsDriverDto?> GetTmsDriverByIdAsync(Guid id, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await _context.TmsDriverRegistrations.Include(x => x.Country)
            .Where(x => x.Id == id)
            .Select(x => new TmsDriverDto(x.Id, x.FirstName, x.LastName, x.FirstName + " " + x.LastName,
                x.LicenseNo, x.LicenseExpireDate, x.CountryId,
                x.Country != null ? x.Country.CountryName : "",
                x.LicenseExpireDate < now))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<TmsDriverDto> CreateTmsDriverAsync(CreateTmsDriverRequest request, CancellationToken ct = default)
    {
        var driver = new TmsDriverRegistration
        {
            FirstName = request.FirstName.Trim(), LastName = request.LastName.Trim(),
            LicenseNo = request.LicenseNo, LicenseExpireDate = request.LicenseExpireDate,
            CountryId = request.CountryId
        };
        _context.TmsDriverRegistrations.Add(driver);
        await _context.SaveChangesAsync(ct);
        return (await GetTmsDriverByIdAsync(driver.Id, ct))!;
    }

    public async Task<TmsDriverDto> UpdateTmsDriverAsync(UpdateTmsDriverRequest request, CancellationToken ct = default)
    {
        var driver = await _context.TmsDriverRegistrations.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException($"TMS Driver {request.Id} not found.");
        driver.FirstName = request.FirstName.Trim(); driver.LastName = request.LastName.Trim();
        driver.LicenseNo = request.LicenseNo; driver.LicenseExpireDate = request.LicenseExpireDate;
        driver.CountryId = request.CountryId;
        await _context.SaveChangesAsync(ct);
        return (await GetTmsDriverByIdAsync(driver.Id, ct))!;
    }

    public async Task DeleteTmsDriverAsync(Guid id, string deleteReason, CancellationToken ct = default)
    {
        var driver = await _context.TmsDriverRegistrations.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"TMS Driver {id} not found.");
        driver.IsDeleted = true; driver.DateDeleted = DateTime.UtcNow;
        driver.DeletedBy = _currentUser.UserName; driver.DeleteReason = deleteReason;
        await _context.SaveChangesAsync(ct);
    }

    // ---- TMS Truck Entries ----
    public async Task<PagedResult<TmsTruckEntryDto>> GetTmsTruckEntriesAsync(TmsTruckEntryListRequest request, CancellationToken ct = default)
    {
        var query = _context.TmsTruckEntries
            .Include(x => x.TmsTruckRegister)
            .Include(x => x.TmsDriverRegistration)
            .Include(x => x.Unit)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TmsTruckRegister != null && x.TmsTruckRegister.TruckNo.Contains(request.TruckNo));
        if (request.UnitId.HasValue) query = query.Where(x => x.UnitId == request.UnitId.Value);
        if (request.Status.HasValue) query = query.Where(x => x.Status == request.Status.Value);
        if (request.DateFrom.HasValue) query = query.Where(x => x.DateArrival >= request.DateFrom.Value);
        if (request.DateTo.HasValue) query = query.Where(x => x.DateArrival <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateArrival)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TmsTruckEntryDto(
                x.Id, x.TmsTruckRegisterId,
                x.TmsTruckRegister != null ? x.TmsTruckRegister.TruckNo : "",
                x.TmsDriverRegistrationId,
                x.TmsDriverRegistration != null ? x.TmsDriverRegistration.FirstName + " " + x.TmsDriverRegistration.LastName : null,
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.DateArrival, x.Status, x.InterchangeNo, x.DateCreated, x.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<TmsTruckEntryDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TmsTruckEntryDto?> GetTmsTruckEntryByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.TmsTruckEntries
            .Include(x => x.TmsTruckRegister).Include(x => x.TmsDriverRegistration).Include(x => x.Unit)
            .Where(x => x.Id == id)
            .Select(x => new TmsTruckEntryDto(x.Id, x.TmsTruckRegisterId,
                x.TmsTruckRegister != null ? x.TmsTruckRegister.TruckNo : "",
                x.TmsDriverRegistrationId,
                x.TmsDriverRegistration != null ? x.TmsDriverRegistration.FirstName + " " + x.TmsDriverRegistration.LastName : null,
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.DateArrival, x.Status, x.InterchangeNo, x.DateCreated, x.CreatedBy))
            .FirstOrDefaultAsync(ct);

    public async Task<TmsTruckEntryDto> CreateTmsTruckEntryAsync(CreateTmsTruckEntryRequest request, CancellationToken ct = default)
    {
        _ = await _context.TmsTruckRegisters.FindAsync(new object[] { request.TmsTruckRegisterId }, ct)
            ?? throw new KeyNotFoundException($"TMS Truck {request.TmsTruckRegisterId} not found.");

        var entry = new TmsTruckEntry
        {
            TmsTruckRegisterId = request.TmsTruckRegisterId,
            TmsDriverRegistrationId = request.TmsDriverRegistrationId,
            UnitId = request.UnitId,
            DateArrival = request.DateArrival,
            Status = TruckStatus.InTerminal
        };
        _context.TmsTruckEntries.Add(entry);
        await _context.SaveChangesAsync(ct);
        return (await GetTmsTruckEntryByIdAsync(entry.Id, ct))!;
    }

    public async Task UpdateTmsTruckEntryStatusAsync(Guid id, TruckStatus status, CancellationToken ct = default)
    {
        var entry = await _context.TmsTruckEntries.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"TMS TruckEntry {id} not found.");
        entry.Status = status;
        await _context.SaveChangesAsync(ct);
    }
}
