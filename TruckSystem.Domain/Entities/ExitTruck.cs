using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class ExitTruck : BaseEntity
{
    public int ExitTruckId { get; set; }
    public int TruckEntryId { get; set; }
    public DateTime DateExit { get; set; }
    public string? WayBillNo { get; set; }
    public string? InterchangeNo { get; set; }
    public string? ReleaseInstruction { get; set; }
    public string? ContainerCondition { get; set; }
    public bool Status { get; set; } = true;
    public string? InterchangeToken { get; set; }
    public DateTime? InterchangeAddedDate { get; set; }
    public string? InterchangeAddedBy { get; set; }

    public TruckEntry? TruckEntry { get; set; }
}
