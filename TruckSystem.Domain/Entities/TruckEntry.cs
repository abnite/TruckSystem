using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TruckEntry : BaseEntity
{
    public int TruckEntryId { get; set; }
    public int TruckRegisterId { get; set; }
    public int DriverId { get; set; }
    public int UnitId { get; set; }
    public DateTime DateArrival { get; set; }
    public LoadingType LoadingType { get; set; }
    public bool LoadStatus { get; set; }
    public TruckStatus Status { get; set; } = TruckStatus.InTerminal;
    public string? InterchangeNo { get; set; }
    public bool Arrive { get; set; } = true;

    public TruckRegister? TruckRegister { get; set; }
    public Driver? Driver { get; set; }
    public Unit? Unit { get; set; }
    public ICollection<ContainerAssignment> ContainerAssignments { get; set; } = new List<ContainerAssignment>();
    public ICollection<WaitingArea> WaitingAreas { get; set; } = new List<WaitingArea>();
    public ICollection<Waiver> Waivers { get; set; } = new List<Waiver>();
    public ICollection<PaymentDetail> PaymentDetails { get; set; } = new List<PaymentDetail>();
    public ExitTruck? ExitTruck { get; set; }
    public Interchange? Interchange { get; set; }
    public TransferNote? TransferNote { get; set; }
}
