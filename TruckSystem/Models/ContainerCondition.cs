using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class ContainerCondition
    {
        [Key]
        public int ContainerConditionId { get; set; }
        [Required]
        public int AssignmentID { get; set; }
        public ContainerAssignment ContainerAssignment { get; set; }
        [Required]
        public int conditionTypeID { get; set; }
        public conditionTypes ConditionTypes { get; set; }
        [Required]
        public string damagePart { get; set; }
        
        public string DamageDescription { get; set; }
        
        public string Severity { get; set; }
        [Required]
        public ApplicationUser AddedBy { get; set; }
        public DateTime? DateAdded { get; set; }
        public Boolean? IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public string DeleteReason { get; set; }
        
        public ContainerCondition()
        {
            DateAdded = DateTime.UtcNow;
            IsDeleted = false;
        }
        
    }
}