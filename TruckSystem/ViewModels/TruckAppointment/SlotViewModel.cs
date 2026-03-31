using System;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class SlotViewModel
    {
        public Guid Id { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int AvailableCapacity { get; set; }
        public int MaxCapacity { get; set; }
        public string Status { get; set; } // "Available", "Limited", "Almost Full", "Full
    }
}