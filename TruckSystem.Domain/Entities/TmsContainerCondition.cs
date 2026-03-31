using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TmsContainerCondition : BaseEntityGuid
{
    public Guid TmsTruckEntryId { get; set; }
    public string ContainerNo { get; set; } = string.Empty;
    public int ConditionTypeId { get; set; }
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }

    public TmsTruckEntry? TmsTruckEntry { get; set; }
    public ConditionType? ConditionType { get; set; }
}
