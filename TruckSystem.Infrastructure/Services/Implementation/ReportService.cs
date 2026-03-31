using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Reports;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.ViewModels;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class ReportService : IReportService
{
    private readonly IApplicationDbContext _context;

    public ReportService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(int? unitId, CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;

        var truckQuery = _context.TruckEntries.AsNoTracking();
        if (unitId.HasValue) truckQuery = truckQuery.Where(x => x.UnitId == unitId.Value);

        var trucksInTerminal = await truckQuery.CountAsync(x => x.Status == TruckStatus.InTerminal, ct);
        var arrivedToday = await truckQuery.CountAsync(x => x.DateArrival.Date == today, ct);

        var exitQuery = _context.ExitTrucks.AsNoTracking();
        if (unitId.HasValue)
            exitQuery = exitQuery.Where(x => x.TruckEntry != null && x.TruckEntry.UnitId == unitId.Value);
        var exitedToday = await exitQuery.CountAsync(x => x.DateExit.Date == today, ct);

        var containersLoaded = await _context.ContainerAssignments.AsNoTracking()
            .CountAsync(x => x.ContainerLoadingStatus == ContainerLoadingStatus.Loaded, ct);

        var activeAppointments = await _context.TruckAppointments.AsNoTracking()
            .CountAsync(x => x.Status == AppointmentStatus.Scheduled, ct);

        // Monthly trend (last 12 months)
        var from = today.AddMonths(-11);
        var monthlyArrivals = await truckQuery
            .Where(x => x.DateArrival >= from)
            .GroupBy(x => new { x.DateArrival.Year, x.DateArrival.Month })
            .Select(g => new MonthlyCountDto(g.Key.Year, g.Key.Month,
                new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM"),
                g.Count()))
            .ToListAsync(ct);

        var monthlyExits = await exitQuery
            .Where(x => x.DateExit >= from)
            .GroupBy(x => new { x.DateExit.Year, x.DateExit.Month })
            .Select(g => new MonthlyCountDto(g.Key.Year, g.Key.Month,
                new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM"),
                g.Count()))
            .ToListAsync(ct);

        return new DashboardSummaryDto(
            trucksInTerminal, exitedToday, arrivedToday,
            0, containersLoaded, activeAppointments,
            monthlyArrivals, monthlyExits);
    }

    public async Task<PagedResult<TruckEntryReportDto>> GetTruckEntryReportAsync(TruckEntryReportRequest request, CancellationToken ct = default)
    {
        var query = _context.TruckEntries
            .Include(x => x.TruckRegister)
            .Include(x => x.Driver)
            .Include(x => x.Unit)
            .Include(x => x.WaitingAreas)
            .Include(x => x.PaymentDetails)
            .AsNoTracking();

        if (request.UnitId.HasValue) query = query.Where(x => x.UnitId == request.UnitId.Value);
        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckRegister != null && x.TruckRegister.TruckNo.Contains(request.TruckNo));
        if (request.Status.HasValue) query = query.Where(x => x.Status == request.Status.Value);
        query = query.Where(x => x.DateArrival >= request.DateFrom && x.DateArrival <= request.DateTo);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateArrival)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new TruckEntryReportDto(
                x.TruckEntryId,
                x.TruckRegister != null ? x.TruckRegister.TruckNo : "",
                x.Driver != null ? x.Driver.FirstName + " " + x.Driver.LastName : "",
                x.Unit != null ? x.Unit.UnitName : "",
                x.DateArrival,
                x.Status,
                x.LoadingType.ToString(),
                x.WaitingAreas.Where(w => !w.IsDeleted).Sum(w => w.DaysSpent),
                x.WaitingAreas.Where(w => !w.IsDeleted).Sum(w => w.PayableDays),
                0m))
            .ToListAsync(ct);

        return new PagedResult<TruckEntryReportDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }

    public async Task<PagedResult<ExitedTruckReportDto>> GetExitedTruckReportAsync(ExitedTruckReportRequest request, CancellationToken ct = default)
    {
        var query = _context.ExitTrucks
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.Driver)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.Unit)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.WaitingAreas)
            .Include(x => x.TruckEntry).ThenInclude(e => e!.PaymentDetails)
            .AsNoTracking();

        if (request.UnitId.HasValue) query = query.Where(x => x.TruckEntry != null && x.TruckEntry.UnitId == request.UnitId.Value);
        if (!string.IsNullOrWhiteSpace(request.TruckNo))
            query = query.Where(x => x.TruckEntry != null && x.TruckEntry.TruckRegister != null && x.TruckEntry.TruckRegister.TruckNo.Contains(request.TruckNo));
        query = query.Where(x => x.DateExit >= request.DateFrom && x.DateExit <= request.DateTo);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.DateExit)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ExitedTruckReportDto(
                x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.TruckEntry != null && x.TruckEntry.Driver != null ? x.TruckEntry.Driver.FirstName + " " + x.TruckEntry.Driver.LastName : "",
                x.TruckEntry != null && x.TruckEntry.Unit != null ? x.TruckEntry.Unit.UnitName : "",
                x.TruckEntry != null ? x.TruckEntry.DateArrival : DateTime.MinValue,
                x.DateExit, x.WayBillNo, x.InterchangeNo,
                x.TruckEntry != null ? x.TruckEntry.WaitingAreas.Where(w => !w.IsDeleted).Sum(w => w.DaysSpent) : 0,
                x.TruckEntry != null ? x.TruckEntry.PaymentDetails.Where(p => !p.IsDeleted).Sum(p => p.PaymentAmount) : 0m))
            .ToListAsync(ct);

        return new PagedResult<ExitedTruckReportDto>
        {
            Items = items, TotalCount = total,
            PageNumber = request.PageNumber, PageSize = request.PageSize
        };
    }
}
