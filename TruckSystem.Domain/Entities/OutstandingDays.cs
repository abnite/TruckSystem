using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class OutstandingDays : BaseEntity
{
    public int OutstandingDaysId { get; set; }
    public int TruckEntryId { get; set; }
    public int DaysOutstanding { get; set; }
    public bool IsResolved { get; set; } = false;
    public DateTime? ResolvedDate { get; set; }
    public string? ResolvedBy { get; set; }

    public TruckEntry? TruckEntry { get; set; }
}
