using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TmsInterchange : BaseEntityGuid
{
    public string InterchangeNo { get; set; } = string.Empty;
    public Guid TmsTruckEntryId { get; set; }
    public DateTime FinalDate { get; set; }
    public string? BLNo { get; set; }
    public string? DONo { get; set; }
    public string DriverNo { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string? GoodDescription { get; set; }
    public string? VesselName { get; set; }
    public string? ShippingLine { get; set; }
    public string TruckBackNo { get; set; } = string.Empty;
    public string Agency { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string AgentPhoneNo { get; set; } = string.Empty;
    public string AgentId { get; set; } = string.Empty;
    public string? SealNumber { get; set; }
    public string? ShippingLineReferenceNo { get; set; }
    public TransferType TransferType { get; set; } = TransferType.Internal;
    public bool IsReceived { get; set; } = false;
    public DateTime? ReceivedDate { get; set; }
    public string? ReceivedByUserId { get; set; }

    public TmsTruckEntry? TmsTruckEntry { get; set; }
}
