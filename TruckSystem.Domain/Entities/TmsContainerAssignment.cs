using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TmsContainerAssignment : BaseEntityGuid
{
    public string? ConbisContainerId { get; set; }
    public string ContainerNo { get; set; } = string.Empty;
    public string? ContainerSize { get; set; }
    public string? DeliveryOrderId { get; set; }
    public string? ShippingLineId { get; set; }
    public string? VesselName { get; set; }
    public string? VoyageNumber { get; set; }
    public string? VoyageRotation { get; set; }
    public DateTime? VesselArrivalDate { get; set; }
    public DateTime? GateInDate { get; set; }
    public Guid TmsTruckEntryId { get; set; }
    public ContainerLoadingStatus ContainerLoadingStatus { get; set; } = ContainerLoadingStatus.Pending;
    public bool TransferStatus { get; set; } = false;
    public string? SealNumber { get; set; }

    public TmsTruckEntry? TmsTruckEntry { get; set; }
}
