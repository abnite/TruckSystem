using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Trucks;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Entities;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class ExitTruckService : IExitTruckService
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public ExitTruckService(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<ExitTruckDto>> GetExitedTrucksAsync(ExitTruckListRequest request, CancellationToken ct = default)
    {
        var query = _context.ExitTrucks
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.Unit)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.TruckRegister != null
                && x.TruckEntry.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (request.UnitId.HasValue)
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.UnitId == request.UnitId.Value);
        if (request.DateFrom.HasValue)
            query = query.Where(x => x.DateExit >= request.DateFrom.Value);
        if (request.DateTo.HasValue)
            query = query.Where(x => x.DateExit <= request.DateTo.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateExit)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ExitTruckDto(
                x.ExitTruckId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.DateExit, x.WayBillNo, x.InterchangeNo, x.ReleaseInstruction, x.ContainerCondition, x.Status))
            .ToListAsync(ct);

        return new PagedResult<ExitTruckDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<ExitTruckDto?> GetExitTruckByIdAsync(int id, CancellationToken ct = default) =>
        await _context.ExitTrucks.Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.ExitTruckId == id)
            .Select(x => new ExitTruckDto(x.ExitTruckId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.DateExit, x.WayBillNo, x.InterchangeNo, x.ReleaseInstruction, x.ContainerCondition, x.Status))
            .FirstOrDefaultAsync(ct);

    public async Task<ExitTruckDto?> GetExitTruckByEntryIdAsync(int truckEntryId, CancellationToken ct = default) =>
        await _context.ExitTrucks.Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.TruckEntryId == truckEntryId)
            .Select(x => new ExitTruckDto(x.ExitTruckId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.DateExit, x.WayBillNo, x.InterchangeNo, x.ReleaseInstruction, x.ContainerCondition, x.Status))
            .FirstOrDefaultAsync(ct);

    public async Task<ExitTruckDto> ProcessExitAsync(CreateExitTruckRequest request, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries
            .Include(x => x.TruckRegister)
            .Include(x => x.WaitingAreas)
            .FirstOrDefaultAsync(x => x.TruckEntryId == request.TruckEntryId, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");

        var alreadyExited = await _context.ExitTrucks.AnyAsync(x => x.TruckEntryId == request.TruckEntryId, ct);
        if (alreadyExited) throw new InvalidOperationException("This truck entry has already been exited.");

        // Close waiting area
        var activeWaiting = entry.WaitingAreas.FirstOrDefault(w => w.ExitDate == null);
        if (activeWaiting != null)
        {
            activeWaiting.ExitDate = request.DateExit;
        }

        var exitTruck = new ExitTruck
        {
            TruckEntryId = request.TruckEntryId,
            DateExit = request.DateExit,
            WayBillNo = request.WayBillNo,
            ReleaseInstruction = request.ReleaseInstruction,
            ContainerCondition = request.ContainerCondition,
            Status = true
        };

        _context.ExitTrucks.Add(exitTruck);

        entry.Status = TruckStatus.Completed;
        if (entry.TruckRegister != null)
            entry.TruckRegister.IsAvailable = true;

        await _context.SaveChangesAsync(ct);
        return (await GetExitTruckByIdAsync(exitTruck.ExitTruckId, ct))!;
    }
}
