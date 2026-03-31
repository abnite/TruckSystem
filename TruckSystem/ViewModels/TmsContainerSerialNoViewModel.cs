using System;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels
{
    public class TmsContainerSerialNoViewModel
    {
        [Required]
        public Guid TmsContainerAssignmentId { get; set; }
        public string TmsContainerSerialNo { get; set; }
    }
}