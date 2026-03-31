using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TmsTruckEntry : BaseEntityGuid
{
    public Guid TmsTruckRegisterId { get; set; }
    public Guid? TmsDriverRegistrationId { get; set; }
    public int UnitId { get; set; }
    public DateTime DateArrival { get; set; }
    public TruckStatus Status { get; set; } = TruckStatus.InTerminal;
    public string? InterchangeNo { get; set; }
    public bool Arrival { get; set; } = true;

    public TmsTruckRegister? TmsTruckRegister { get; set; }
    public TmsDriverRegistration? TmsDriverRegistration { get; set; }
    public Unit? Unit { get; set; }
    public ICollection<TmsActivity> Activities { get; set; } = new List<TmsActivity>();
    public ICollection<TmsContainerAssignment> ContainerAssignments { get; set; } = new List<TmsContainerAssignment>();
    public TmsExitTruck? ExitTruck { get; set; }
    public TmsInterchange? Interchange { get; set; }
}
