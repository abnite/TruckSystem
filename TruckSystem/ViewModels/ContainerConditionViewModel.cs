using System.ComponentModel.DataAnnotations;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class ContainerConditionViewModel
    {  
        [Required]
        public int AssignmentID { get; set; }
        [Required]
        public int conditionTypeID { get; set; }
        [Required]
        public string damagePart { get; set; }
        public string DamageDescription { get; set; }
        
        public string Severity { get; set; }

    }
}