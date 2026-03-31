using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TransferNote : BaseEntity
{
    public int TransferNoteId { get; set; }
    public string TransferNoteNo { get; set; } = string.Empty;
    public int TruckEntryId { get; set; }
    public DateTime FinalDate { get; set; }
    public string? BLNo { get; set; }
    public string? DONo { get; set; }
    public string DriverNo { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string? GoodDescription { get; set; }
    public string TruckBackNo { get; set; } = string.Empty;
    public string Agency { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string AgentPhoneNo { get; set; } = string.Empty;
    public string AgentId { get; set; } = string.Empty;
    public string? SealNumber { get; set; }
    public string? ShippingLineReferenceNo { get; set; }
    public bool ArrivalStatus { get; set; } = false;
    public string? AddedBy { get; set; }
    public DateTime? DateAdded { get; set; }

    public TruckEntry? TruckEntry { get; set; }
}
