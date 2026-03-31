using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class WaitingArea : BaseEntity
{
    public int WaitingId { get; set; }
    public int TruckEntryId { get; set; }
    public DateTime EntryDate { get; set; }
    public DateTime? ExitDate { get; set; }
    public int DaysSpent { get; set; }
    public int PayableDays { get; set; }
    public int DaysPaid { get; set; }
    public string? InvoiceNo { get; set; }

    public TruckEntry? TruckEntry { get; set; }
}
