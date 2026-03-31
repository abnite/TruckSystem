using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Waivers;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class WaiverService : IWaiverService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public WaiverService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<WaiverDto>> GetWaiversAsync(WaiverListRequest request, CancellationToken ct = default)
    {
        var query = _context.Waivers
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.Unit)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.TruckRegister != null
                && x.TruckEntry.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (request.UnitId.HasValue)
            query = query.Where(x => x.UnitId == request.UnitId.Value);
        if (request.DateFrom.HasValue)
            query = query.Where(x => x.DateCreated >= request.DateFrom.Value);
        if (request.DateTo.HasValue)
            query = query.Where(x => x.DateCreated <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateCreated)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new WaiverDto(
                x.WaiverId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.WaitingId, x.UnitId,
                x.Unit != null ? x.Unit.UnitName : "",
                x.WaivedDays, x.Reason, x.DateCreated, x.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<WaiverDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<WaiverDto?> GetWaiverByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Waivers
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.Unit)
            .Where(x => x.WaiverId == id)
            .Select(x => new WaiverDto(x.WaiverId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.WaitingId, x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.WaivedDays, x.Reason, x.DateCreated, x.CreatedBy))
            .FirstOrDefaultAsync(ct);

    public async Task<IEnumerable<WaiverDto>> GetWaiversForTruckEntryAsync(int truckEntryId, CancellationToken ct = default) =>
        await _context.Waivers
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.Unit)
            .Where(x => x.TruckEntryId == truckEntryId)
            .Select(x => new WaiverDto(x.WaiverId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.WaitingId, x.UnitId, x.Unit != null ? x.Unit.UnitName : "",
                x.WaivedDays, x.Reason, x.DateCreated, x.CreatedBy))
            .ToListAsync(ct);

    public async Task<WaiverDto> CreateWaiverAsync(CreateWaiverRequest request, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries.Include(x => x.Unit)
            .FirstOrDefaultAsync(x => x.TruckEntryId == request.TruckEntryId, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");

        var maxSetting = await _context.WaiveDaysSettings
            .Where(w => w.UnitId == entry.UnitId && w.IsActive && !w.IsDeleted)
            .Select(w => w.MaxWaiverDays).FirstOrDefaultAsync(ct);

        var existingWaivedDays = await _context.Waivers
            .Where(w => w.TruckEntryId == request.TruckEntryId && !w.IsDeleted)
            .SumAsync(w => w.WaivedDays, ct);

        if (maxSetting > 0 && (existingWaivedDays + request.WaivedDays) > maxSetting)
            throw new InvalidOperationException($"Cannot waive {request.WaivedDays} more days. Maximum allowed is {maxSetting} (already waived: {existingWaivedDays}).");

        var waiver = new Waiver
        {
            TruckEntryId = request.TruckEntryId,
            WaitingId = request.WaitingId,
            UnitId = entry.UnitId,
            WaivedDays = request.WaivedDays,
            Reason = request.Reason,
            Token = Guid.NewGuid().ToString("N")[..8].ToUpper()
        };

        _context.Waivers.Add(waiver);
        await _context.SaveChangesAsync(ct);
        return (await GetWaiverByIdAsync(waiver.WaiverId, ct))!;
    }

    public async Task DeleteWaiverAsync(int id, string deleteReason, CancellationToken ct = default)
    {
        var waiver = await _context.Waivers.FindAsync(new object[] { id }, ct)
            ?? throw new KeyNotFoundException($"Waiver {id} not found.");

        waiver.IsDeleted = true;
        waiver.DateDeleted = DateTime.UtcNow;
        waiver.DeletedBy = _currentUser.UserName;
        waiver.DeleteReason = deleteReason;

        await _context.SaveChangesAsync(ct);
    }
}
