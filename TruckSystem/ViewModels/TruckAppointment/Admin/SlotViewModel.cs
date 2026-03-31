using System;

namespace TruckSystem.ViewModels.TruckAppointment.Admin
{
    public class SlotViewModel
    {
        public Guid Id { get; set; }
        public string Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Terminal { get; set; }
        public int MaxTrucks { get; set; }
        public int BookedTrucks { get; set; }
        public bool IsActive { get; set; }
        
        public int AvailableTrucks => MaxTrucks - BookedTrucks;
        public string Status => 
            AvailableTrucks == 0 ? "Full" : 
            AvailableTrucks < MaxTrucks * 0.3 ? "Limited" : 
            "Available";
    }
}