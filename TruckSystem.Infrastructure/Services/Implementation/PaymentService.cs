using Microsoft.EntityFrameworkCore;
using TruckSystem.Application.Context;
using TruckSystem.Application.DTO.Payments;
using TruckSystem.Application.Interfaces;
using TruckSystem.Domain.Entities;

namespace TruckSystem.Infrastructure.Services.Implementation;

public class PaymentService : IPaymentService
{
    private readonly IApplicationDbContext _context;

    public PaymentService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PaymentDto>> GetPaymentsForTruckEntryAsync(int truckEntryId, CancellationToken ct = default) =>
        await _context.PaymentDetails
            .Include(x => x.TruckEntry).ThenInclude(e => e!.TruckRegister)
            .Include(x => x.ExtraDaysCharge)
            .Where(x => x.TruckEntryId == truckEntryId && !x.IsDeleted)
            .Select(x => new PaymentDto(x.PaymentId, x.TruckEntryId,
                x.TruckEntry != null && x.TruckEntry.TruckRegister != null ? x.TruckEntry.TruckRegister.TruckNo : "",
                x.PaymentAmount, x.PaidDays, x.ChargeId,
                x.ExtraDaysCharge != null ? x.ExtraDaysCharge.ChargeAmount : 0m,
                x.Status, x.DateCreated))
            .ToListAsync(ct);

    public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken ct = default)
    {
        var entry = await _context.TruckEntries.FindAsync(new object[] { request.TruckEntryId }, ct)
            ?? throw new KeyNotFoundException($"TruckEntry {request.TruckEntryId} not found.");
        var charge = await _context.ExtraDaysCharges.FindAsync(new object[] { request.ChargeId }, ct)
            ?? throw new KeyNotFoundException($"ExtraDaysCharge {request.ChargeId} not found.");

        var payment = new PaymentDetail
        {
            TruckEntryId = request.TruckEntryId,
            PaymentAmount = request.PaymentAmount,
            PaidDays = request.PaidDays,
            ChargeId = request.ChargeId,
            Status = true
        };
        _context.PaymentDetails.Add(payment);
        await _context.SaveChangesAsync(ct);
        return new PaymentDto(payment.PaymentId, payment.TruckEntryId,
            entry.TruckRegister?.TruckNo ?? "", payment.PaymentAmount, payment.PaidDays,
            payment.ChargeId, charge.ChargeAmount, payment.Status, payment.DateCreated);
    }
}
