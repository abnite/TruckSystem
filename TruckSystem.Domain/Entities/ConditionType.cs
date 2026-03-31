using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ConditionType : BaseEntity
{
    public int ConditionTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
