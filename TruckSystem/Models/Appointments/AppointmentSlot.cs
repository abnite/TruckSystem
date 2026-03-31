using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models.Appointments
{
    public class AppointmentSlot:EntityHelper
    {
        [Required]
        public DateTime SlotDate { get; set; }  // Using DateTime instead of DateOnly
    
        [Required]
        public TimeSpan StartTime { get; set; }  // Using TimeSpan instead of TimeOnly
    
        [Required]
        public TimeSpan EndTime { get; set; }
    
        [Required]
        [Range(1, 1000)]
        public int MaxTrucks { get; set; } = 300;
    
        [Required]
        public string TerminalLocation { get; set; }
    
        public bool IsActive { get; set; } = true;
    
        public virtual ICollection<TruckAppointment> Appointments { get; set; }
    }
}