using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class TmsContainerConditionViewModel
    {  
        [Required]
        public Guid TmsContainerAssignmentId { get; set; }
        [Required]
        public int conditionTypeID { get; set; }
        [Required]
        public string damagePart { get; set; }
        public string DamageDescription { get; set; }
        
        public string Severity { get; set; }

    }
}