using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TmsActivity : BaseEntityGuid
{
    public Guid TmsTruckEntryId { get; set; }
    public ActivityType ActivityType { get; set; }
    public string? ContainerNumber { get; set; }
    public int UnitId { get; set; }
    public DateTime ActivityDateTime { get; set; }
    public string? Notes { get; set; }
    public ActivityStatus Status { get; set; } = ActivityStatus.InProgress;

    public TmsTruckEntry? TmsTruckEntry { get; set; }
    public Unit? Unit { get; set; }
}
