using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ContainerDetail : BaseEntity
{
    public int ContainerId { get; set; }
    public string? ConId { get; set; }
    public string ContainerNo { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public DateTime DateArrival { get; set; }
    public int UnitId { get; set; }

    public Unit? Unit { get; set; }
    public ICollection<ContainerAssignment> Assignments { get; set; } = new List<ContainerAssignment>();
}
