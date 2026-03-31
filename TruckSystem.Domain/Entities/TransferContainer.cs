using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TransferContainer : BaseEntity
{
    public int TransferContainerId { get; set; }
    public int TransferId { get; set; }
    public int ContainerId { get; set; }

    public Transfer? Transfer { get; set; }
    public ContainerDetail? ContainerDetail { get; set; }
}
