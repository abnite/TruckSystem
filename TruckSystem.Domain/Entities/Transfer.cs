using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class Transfer : BaseEntity
{
    public int TransferId { get; set; }
    public int FromTruckEntryId { get; set; }
    public int ToTruckEntryId { get; set; }
    public DateTime DateTransferred { get; set; }
    public string? Reason { get; set; }

    public TruckEntry? FromTruckEntry { get; set; }
    public TruckEntry? ToTruckEntry { get; set; }
    public ICollection<TransferContainer> TransferContainers { get; set; } = new List<TransferContainer>();
}
