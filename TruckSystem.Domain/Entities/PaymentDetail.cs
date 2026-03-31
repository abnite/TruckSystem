using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class PaymentDetail : BaseEntity
{
    public int PaymentId { get; set; }
    public decimal PaymentAmount { get; set; }
    public int TruckEntryId { get; set; }
    public int PaidDays { get; set; }
    public int ChargeId { get; set; }
    public bool Status { get; set; } = true;

    public TruckEntry? TruckEntry { get; set; }
    public ExtraDaysCharge? ExtraDaysCharge { get; set; }
}
