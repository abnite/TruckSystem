using TruckSystem.Application.DTO.Payments;
using TruckSystem.Application.ViewModels;

namespace TruckSystem.Application.Interfaces;

public interface IPaymentService
{
    Task<IEnumerable<PaymentDto>> GetPaymentsForTruckEntryAsync(int truckEntryId, CancellationToken ct = default);
    Task<PaymentDto> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken ct = default);
}
