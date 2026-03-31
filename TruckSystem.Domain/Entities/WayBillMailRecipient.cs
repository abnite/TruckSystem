using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class WayBillMailRecipient : BaseEntity
{
    public int WayBillMailRecipientId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }
    public bool IsActive { get; set; } = true;
}
