using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TmsContainerCondition:EntityHelper
    {
        [Required]
        public Guid TmsContainerAssignmentId { get; set; }
        public TmsContainerAssignment TmsContainerAssignment { get; set; }
        [Required]
        public int conditionTypeID { get; set; }
        public conditionTypes ConditionTypes { get; set; }
        [Required]
        public string damagePart { get; set; }
        
        public string DamageDescription { get; set; }
        
        public string Severity { get; set; }
        
        public TmsContainerCondition()
        {
            DateAdded = DateTime.UtcNow;
            IsDeleted = false;
        }
        
    }
}