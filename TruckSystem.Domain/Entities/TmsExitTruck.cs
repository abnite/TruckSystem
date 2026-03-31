using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class TmsExitTruck : BaseEntityGuid
{
    public Guid TmsTruckEntryId { get; set; }
    public DateTime ExitDateTime { get; set; }
    public string? ExitGateDescription { get; set; }
    public string? DestinationTerminal { get; set; }
    public bool Status { get; set; } = true;

    public TmsTruckEntry? TmsTruckEntry { get; set; }
}
