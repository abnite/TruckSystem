using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class AppointmentRequest
    {
        public string InvoiceNumber { get; set; }
        public Guid SlotId { get; set; }
        public string TruckId { get; set; }
        public string EmailAddress { get; set; }
        public string AgencyName { get; set; }
        public bool SendSMS { get; set; }
        public List<AppointmentTruck> Trucks { get; set; } = new List<AppointmentTruck>();

       // public List<string> ContainerNumbers { get; set; } = new List<string>();
    }
    
    public class AppointmentTruck
    {
        public string TruckId { get; set; }
        public string DriverName { get; set; }
        public string DriverContact { get; set; }
        public List<string> ContainerNumbers { get; set; } = new List<string>();
    }
}