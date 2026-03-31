using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;
using TruckSystem.Domain.Enums;
using TruckSystem.Infrastructure.Helpers;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class TruckService : ITruckService
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;

    public TruckService(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUser)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
    }

    // ---- TruckRegister ----

    public async Task<PagedResult<TruckRegisterDto>> GetTruckRegistersAsync(TruckRegisterListRequest request, CancellationToken ct = default)
    {
        var query = _context.TruckRegisters.Include(x => x.Country).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            query = query.Where(x => x.TruckNo.Contains(request.SearchTerm));
        if (request.CountryId.HasValue)
            query = query.Where(x => x.CountryId == request.CountryId.Value);
        if (request.IsAvailable.HasValue)
            query = query.Where(x => x.IsAvailable == request.IsAvailable.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.TruckNo)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TruckRegisterDto(x.TruckRegisterId, x.TruckNo, x.CountryId,
                x.Country != null ? x.Country.CountryName : "", x.AxleType, x.IsAvailable, x.Colour, x.DateCreated))
            .ToListAsync(ct);

        return new PagedResult<TruckRegisterDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TruckRegisterDto?> GetTruckRegisterByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.TruckRegisters
            .Include(x => x.Country)
            .Where(x => x.TruckRegisterId == id)
            .Select(x => new TruckRegisterDto(x.TruckRegisterId, x.TruckNo, x.CountryId,
                x.Country != null ? x.Country.CountryName : "", x.AxleType, x.IsAvailable, x.Colour, x.DateCreated))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<TruckRegisterDto?> GetTruckRegisterByTruckNoAsync(string truckNo, CancellationToken ct = default)
    {
        return await _context.TruckRegisters
            .Include(x => x.Country)
            .Where(x => x.TruckNo == truckNo.ToUpper())
            .Select(x => new TruckRegisterDto(x.TruckRegisterId, x.TruckNo, x.CountryId,
                x.Country != null ? x.Country.CountryName : "", x.AxleType, x.IsAvailable, x.Colour, x.DateCreated))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<TruckRegisterDto> CreateTruckRegisterAsync(CreateTruckRegisterRequest request, CancellationToken ct = default)
    {
        var truckNo = request.TruckNo.Trim().ToUpper().Replace(" ", "");
        var existing = await _context.TruckRegisters.AnyAsync(x => x.TruckNo == truckNo, ct);
        if (existing) throw new InvalidOperationException($"Truck '{truckNo}' is already registered.");

        var truck = new TruckRegister
        {
            TruckNo = truckNo,
            CountryId = request.CountryId,
            AxleType = request.AxleType,
            Colour = request.Colour,
            IsAvailable = true
        };

        _context.TruckRegisters.Add(truck);
        await _context.SaveChangesAsync(ct);

        return (await GetTruckRegisterByIdAsync(truck.TruckRegisterId, ct))!;
    }

    public async Task<TruckRegisterDto> UpdateTruckRegisterAsync(UpdateTruckRegisterRequest request, CancellationToken ct = default)
    {
        var truck = await _context.TruckRegisters.FindAsync(new object[] { request.TruckRegisterId }, ct)
            ?? throw new KeyNotFoundException($"Truck register {request.TruckRegisterId} not found.");

        var truckNo = request.TruckNo.Trim().ToUpper().Replace(" ", "");
        var duplicate = await _context.TruckRegisters
            .AnyAsync(x => x.TruckNo == truckNo && x.TruckRegisterId != request.TruckRegisterId, ct);
        if (duplicate) throw new InvalidOperationException($"Truck number '{truckNo}' is already in use.");

        truck.TruckNo = truckNo;
        truck.CountryId = request.CountryId;
        truck.AxleType = request.AxleType;
        truck.Colour = request.Colour;
        truck.IsAvailable = request.IsAvailable;

        await _context.SaveChangesAsync(ct);
        return (await GetTruckRegisterByIdAsync(truck.TruckRegisterId, ct))!;
    }

    public async Task DeleteTruckRegisterAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var truck = await _context.TruckRegisters.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Truck register {id} not found.");

        truck.IsDeleted = true;
        truck.DateDeleted = DateTime.UtcNow;
        truck.DeletedBy = _currentUser.UserName;
        truck.DeleteReason = deleteReason;

        await _context.SaveChangesAsync(ct);
    }

    // ---- TruckEntry ----

    public async Task<PagedResult<TruckEntryDto>> GetTruckEntriesAsync(TruckEntryListRequest request, CancellationToken ct = default)
    {
        var query = _context.TruckEntries
            .Include(x => x.TruckRegister)
            .Include(x => x.Driver)
            .Include(x => x.Unit)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckRegister != null && x.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (!string.IsNullOrWhiteSpace(request.DriverName))
            query = query.Where(x => x.Driver != null &&
                (x.Driver.FirstName + " " + x.Driver.LastName).Contains(request.DriverName));
        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);
        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);
        if (request.DateFrom.HasValue)
            query = query.Where(x => x.DateArrival >= request.DateFrom.Value);
        if (request.DateTo.HasValue)
            query = query.Where(x => x.DateArrival <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateArrival)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TruckEntryDto(
                x.TruckEntryId,
                x.TruckRegisterId,
                x.TruckRegister != null ? x.TruckRegister.TruckNo : "",
                x.DriverId,
                x.Driver != null ? x.Driver.FirstName + " " + x.Driver.LastName : "",
                x.UnitId,
                x.Unit != null ? x.Unit.UnitName : "",
                x.DateArrival,
                x.LoadingType,
                x.LoadStatus,
                x.Status,
                x.InterchangeNo,
                x.DateCreated,
                x.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<TruckEntryDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<TruckEntryDto?> GetTruckEntryByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.TruckEntries
            .Include(x => x.TruckRegister)
            .Include(x => x.Driver)
            .Include(x => x.Unit)
            .Where(x => x.TruckEntryId == id)
            .Select(x => new TruckEntryDto(
                x.TruckEntryId, x.TruckRegisterId,
                x.TruckRegister != null ? x.TruckRegister.TruckNo : "",
                x.DriverId,
                x.Driver != null ? x.Driver.FirstName + " " + x.Driver.LastName : "",
                x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.DateArrival, x.LoadingType, x.LoadStatus, x.Status,
                x.InterchangeNo, x.DateCreated, x.CreatedBy))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<TruckEntryDto> CreateTruckEntryAsync(CreateTruckEntryRequest request, CancellationToken ct = default)
    {
        var truckRegister = await _context.TruckRegisters.FindAsync(new object[] { request.TruckRegisterId }, ct)
            ?? throw new KeyNotFoundException($"Truck register {request.TruckRegisterId} not found.");
        _ = await _context.Drivers.FindAsync(new object[] { request.DriverId }, ct)
            ?? throw new KeyNotFoundException($"Driver {request.DriverId} not found.");
        _ = await _context.Units.FindAsync(new object[] { request.UnitId }, ct)
            ?? throw new KeyNotFoundException($"Unit {request.UnitId} not found.");

        var entry = new TruckEntry
        {
            TruckRegisterId = request.TruckRegisterId,
            DriverId = request.DriverId,
            UnitId = request.UnitId,
            DateArrival = request.DateArrival,
            LoadingType = request.LoadingType,
            LoadStatus = request.LoadStatus,
            Status = TruckStatus.InTerminal,
            Arrive = true
        };

        _context.TruckEntries.Add(entry);
        await _context.SaveChangesAsync(ct);

        // Open waiting area — entry.TruckEntryId is now set by EF after the first save
        _context.WaitingAreas.Add(new WaitingArea
        {
            TruckEntryId = entry.TruckEntryId,
            EntryDate = request.DateArrival,
            DaysSpent = 0,
            PayableDays = 0,
            DaysPaid = 0
        });
        await _context.SaveChangesAsync(ct);

        truckRegister.IsAvailable = false;
        await _context.SaveChangesAsync(ct);

        return (await GetTruckEntryByIdAsync(entry.TruckEntryId, ct))!;
    }

    public async Task<TruckEntryDto> UpdateTruckEntryAsync(UpdateTruckEntryRequest request, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries.FindAsync(new object[] { request.TruckEntryId }, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");

        entry.DriverId = request.DriverId;
        entry.DateArrival = request.DateArrival;
        entry.LoadingType = request.LoadingType;
        entry.LoadStatus = request.LoadStatus;

        await _context.SaveChangesAsync(ct);
        return (await GetTruckEntryByIdAsync(entry.TruckEntryId, ct))!;
    }

    public async Task<TruckEntryDto> ChangeDriverAsync(ChangeDriverRequest request, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries.FindAsync(new object[] { request.TruckEntryId }, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");
        _ = await _context.Drivers.FindAsync(new object[] { request.NewDriverId }, ct)
            ?? throw new KeyNotFoundException($"Driver {request.NewDriverId} not found.");

        entry.DriverId = request.NewDriverId;
        await _context.SaveChangesAsync(ct);
        return (await GetTruckEntryByIdAsync(entry.TruckEntryId, ct))!;
    }

    public async Task DeleteTruckEntryAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {id} not found.");

        entry.IsDeleted = true;
        entry.DateDeleted = DateTime.UtcNow;
        entry.DeletedBy = _currentUser.UserName;
        entry.DeleteReason = deleteReason;

        await _context.SaveChangesAsync(ct);
    }

    public async Task<TruckEntryDaysSummaryDto> GetDaysSummaryAsync(int truckEntryId, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries
            .Include(x => x.TruckRegister)
            .Include(x => x.WaitingAreas)
            .Include(x => x.Waivers)
            .Include(x => x.PaymentDetails).ThenInclude(p => p.ExtraDaysCharge)
            .FirstOrDefaultAsync(x => x.TruckEntryId == truckEntryId, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {truckEntryId} not found.");

        var waitingArea = entry.WaitingAreas.FirstOrDefault(w => w.ExitDate == null);
        var waivedDays = entry.Waivers.Sum(w => w.WaivedDays);
        var paidDays = entry.PaymentDetails.Sum(p => p.PaidDays);
        var chargeAmount = entry.PaymentDetails.FirstOrDefault()?.ExtraDaysCharge?.ChargeAmount ?? 0;

        var daysSpent = waitingArea?.DaysSpent ?? 0;
        var payableDays = Math.Max(0, waitingArea?.PayableDays ?? 0 - waivedDays);
        var remaining = Math.Max(0, payableDays - paidDays);

        return new TruckEntryDaysSummaryDto(
            entry.TruckEntryId,
            entry.TruckRegister?.TruckNo ?? "",
            entry.DateArrival,
            daysSpent,
            payableDays,
            paidDays,
            remaining,
            remaining * chargeAmount);
    }
}
