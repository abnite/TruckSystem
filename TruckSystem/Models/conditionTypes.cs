using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class conditionTypes
    {
        [Key]
        public int conditionTypeID { get; set; }
        [Required]
        public string conditionType { get; set; }
        public ApplicationUser AddedBy { get; set; }
        public DateTime? DateAdded { get; set; }
        public Boolean? IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public string DeleteReason { get; set; }

        public conditionTypes()
        {
            DateAdded = DateTime.UtcNow;
            IsDeleted = false;
        }
    }
}