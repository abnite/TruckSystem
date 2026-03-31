using TruckSystem.Domain.CommonEntity;

namespace TruckSystem.Domain.Entities;

public class AppointmentSlot : BaseEntityGuid
{
    public DateTime SlotDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int MaxTrucks { get; set; } = 300;
    public string TerminalLocation { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<TruckAppointment> Appointments { get; set; } = new List<TruckAppointment>();
}
