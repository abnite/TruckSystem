using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ExtraDaysCharge : BaseEntity
{
    public int ChargeId { get; set; }
    public decimal ChargeAmount { get; set; }
    public bool Status { get; set; } = true;
}
