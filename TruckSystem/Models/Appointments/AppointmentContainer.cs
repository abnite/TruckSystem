using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models.Appointments
{
    public class AppointmentContainer:EntityHelper
    {
        public Guid AppointmentId { get; set; }
        public TruckAppointment TruckAppointment { get; set; }
    
        [Required]
        [StringLength(30)]
        public string ContainerNo { get; set; }
    }
}