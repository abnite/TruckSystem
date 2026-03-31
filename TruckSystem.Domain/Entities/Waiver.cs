using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class Waiver : BaseEntity
{
    public int WaiverId { get; set; }
    public int TruckEntryId { get; set; }
    public int WaitingId { get; set; }
    public int UnitId { get; set; }
    public int WaivedDays { get; set; }
    public string? Token { get; set; }
    public string? Reason { get; set; }

    public TruckEntry? TruckEntry { get; set; }
    public WaitingArea? WaitingArea { get; set; }
    public Unit? Unit { get; set; }
}
