using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models.Appointments
{
    public class TruckAppointment:EntityHelper
    {
        [Required]
        [StringLength(20)]
        public string ConbisInvoiceId { get; set; }
    
        public Guid AppointmentSlotId { get; set; }
       // public AppointmentSlot AppointmentSlot { get; set; }
       [ForeignKey("AppointmentSlotId")]
        public AppointmentSlot Slot { get; set; }

        
    
        [Required]
        [StringLength(20)]
        public string TruckLicense { get; set; }
    
        [Required]
        [StringLength(100)]
        public string DriverName { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string AgencyName { get; set; }
        [Required]
        [StringLength(1000)]
        public string AgencyEmail { get; set; }
    
        [Required]
        [Phone]
        public string DriverContact { get; set; }
    
        public string Status { get; set; } = "Scheduled"; 
    
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
        public DateTime? UpdatedAt { get; set; }
        public string ReferenceNumber{get;set;}
        [Display(Name = "Check-In Time")]
        public DateTime? CheckInTime { get; set; }

        [Display(Name = "Completion Time")]
        public DateTime? CompletionTime { get; set; }

        [Display(Name = "Cancellation Reason")]
        [StringLength(255)]
        public string CancellationReason { get; set; }

        
       
        public virtual ICollection<AppointmentContainer> Containers { get; set; }
    }
    
    public enum AppointmentStatus
    {
        Scheduled,
        CheckedIn,
        Completed,
        Cancelled,
        NoShow
    }
}