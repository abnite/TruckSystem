using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class ContainerAssignment : BaseEntity
{
    public int AssignmentId { get; set; }
    public int ContainerId { get; set; }
    public int TruckEntryId { get; set; }
    public ContainerLoadingStatus ContainerLoadingStatus { get; set; } = ContainerLoadingStatus.Pending;
    public DateTime DateLoaded { get; set; }
    public string? SessionContainerNo { get; set; }

    public ContainerDetail? ContainerDetail { get; set; }
    public TruckEntry? TruckEntry { get; set; }
}
