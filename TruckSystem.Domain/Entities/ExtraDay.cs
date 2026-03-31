using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ExtraDay : BaseEntity
{
    public int ExtraDayId { get; set; }
    public int TruckEntryId { get; set; }
    public int WaiverId { get; set; }
    public int PaidDays { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? Token { get; set; }

    public TruckEntry? TruckEntry { get; set; }
}
