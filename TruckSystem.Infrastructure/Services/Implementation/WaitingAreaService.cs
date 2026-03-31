using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Payments;
using TruckSystem.Application.Interfaces;
using TruckSystem.Infrastructure.Helpers;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class WaitingAreaService : IWaitingAreaService
{
    private readonly IApplicationDbContext _context;
    private readonly DateCalculationHelper _dateHelper;

    public WaitingAreaService(IApplicationDbContext context, DateCalculationHelper dateHelper)
    {
        _context = context;
        _dateHelper = dateHelper;
    }

    public async Task<WaitingAreaDto?> GetActiveWaitingAreaAsync(int truckEntryId, CancellationToken ct = default)
    {
        return await _context.WaitingAreas
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Where(x => x.TruckEntryId == truckEntryId && x.ExitDate == null && !x.IsDeleted)
            .Select(x => new WaitingAreaDto(
                x.WaitingId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.EntryDate, x.ExitDate, x.DaysSpent, x.PayableDays, x.DaysPaid, x.InvoiceNo))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<DaysCalculationDto> CalculateDaysAsync(int truckEntryId, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries
            .Include(x => x.Unit)
            .Include(x => x.Waivers)
            .Include(x => x.PaymentDetails).ThenInclude(p => p.ExtraDaysCharge)
            .FirstOrDefaultAsync(x => x.TruckEntryId == truckEntryId && !x.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {truckEntryId} not found.");

        var now = DateTime.UtcNow;
        var freeDays = entry.Unit?.UnitFreeDays ?? 0;
        var totalNights = (int)(now.Date - entry.DateArrival.Date).TotalDays;
        var payableNights = await _dateHelper.GetPayableNightsAsync(entry.DateArrival, now, ct);
        payableNights = Math.Max(0, payableNights - freeDays);

        var waivedDays = entry.Waivers.Where(w => !w.IsDeleted).Sum(w => w.WaivedDays);
        var paidDays = entry.PaymentDetails.Where(p => !p.IsDeleted).Sum(p => p.PaidDays);
        var chargeAmount = _context.ExtraDaysCharges
            .Where(c => c.Status).OrderByDescending(c => c.DateCreated)
            .Select(c => c.ChargeAmount).FirstOrDefault();

        var remainingPayable = Math.Max(0, payableNights - waivedDays - paidDays);

        return new DaysCalculationDto(
            truckEntryId, entry.DateArrival,
            totalNights, payableNights,
            waivedDays, paidDays,
            remainingPayable, chargeAmount,
            remainingPayable * chargeAmount);
    }

    public async Task<int> GetPayableNightsAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default) =>
        await _dateHelper.GetPayableNightsAsync(startDate, endDate, ct);
}
