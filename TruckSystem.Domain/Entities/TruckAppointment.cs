using TruckSystem.Domain.CommonEntity;
using TruckSystem.Domain.Enums;

namespace TruckSystem.Domain.Entities;

public class TruckAppointment : BaseEntityGuid
{
    public string ConbisInvoiceId { get; set; } = string.Empty;
    public Guid AppointmentSlotId { get; set; }
    public string TruckLicense { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string AgencyName { get; set; } = string.Empty;
    public string AgencyEmail { get; set; } = string.Empty;
    public string DriverContact { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public DateTime? CheckInTime { get; set; }
    public DateTime? CompletionTime { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? ReferenceNumber { get; set; }

    public AppointmentSlot? Slot { get; set; }
    public ICollection<AppointmentContainer> Containers { get; set; } = new List<AppointmentContainer>();
}
