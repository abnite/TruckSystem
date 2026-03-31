using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.Dtos
{
    public class AppointmentDetailsDto
    {
        public Guid Id { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime SlotDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Terminal { get; set; }
        public string TruckLicense { get; set; }
        public string DriverName { get; set; }
        public List<string> Containers { get; set; } = new List<string>();
    }
}