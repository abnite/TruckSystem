using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TerminalTransitConfig : BaseEntity
{
    public int TerminalTransitConfigId { get; set; }
    public int UnitId { get; set; }
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public Unit? Unit { get; set; }
}
