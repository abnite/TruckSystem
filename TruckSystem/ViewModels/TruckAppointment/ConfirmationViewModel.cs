using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class ConfirmationViewModel
    {
        public Guid AppointmentId { get; set; }
        public string ReferenceNumber { get; set; }
        public string AppointmentDate { get; set; }
        public string TimeSlot { get; set; }
        public string Terminal { get; set; }
        public string TruckLicense { get; set; }
        public string DriverName { get; set; }
        public List<string> Containers { get; set; } = new List<string>();
        public string QrCodeData { get; set; } // Base64 
    }
}