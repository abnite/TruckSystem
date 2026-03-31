using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ContainerCondition : BaseEntity
{
    public int ContainerConditionId { get; set; }
    public int TruckEntryId { get; set; }
    public int ConditionTypeId { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }

    public TruckEntry? TruckEntry { get; set; }
    public ConditionType? ConditionType { get; set; }
}
