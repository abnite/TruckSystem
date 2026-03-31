using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class AppointmentContainer : BaseEntityGuid
{
    public Guid TruckAppointmentId { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string? ContainerSize { get; set; }
    public string? ContainerType { get; set; }

    public TruckAppointment? TruckAppointment { get; set; }
}
