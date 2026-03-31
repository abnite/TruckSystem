using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class VesselActivityReport : BaseEntityGuid
{
    public string VesselName { get; set; } = string.Empty;
    public string? VoyageNumber { get; set; }
    public DateTime? ArrivalDate { get; set; }
    public DateTime? DepartureDate { get; set; }
    public int UnitId { get; set; }
    public string? Notes { get; set; }

    public Unit? Unit { get; set; }
}
