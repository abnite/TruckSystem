using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class SlotConfiguration : BaseEntityGuid
{
    public TimeSpan DayStartTime { get; set; }
    public TimeSpan DayEndTime { get; set; }
    public int SlotDurationMinutes { get; set; } = 60;
    public int MaxTrucksPerSlot { get; set; } = 300;
    public int DaysInAdvance { get; set; } = 7;
    public bool AutoGenerateEnabled { get; set; } = true;
    public string TerminalLocations { get; set; } = string.Empty;
}
