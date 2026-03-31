using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class WaiveDaysSetting : BaseEntity
{
    public int WaiveDaysSettingId { get; set; }
    public int UnitId { get; set; }
    public int MaxWaiverDays { get; set; }
    public bool IsActive { get; set; } = true;

    public Unit? Unit { get; set; }
}
