using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.CommonEntity
{
    public class EntityHelper
    {
        [Key] 
        public Guid Id { get; set; }
        public DateTime DateAdded { get; set; }
        public ApplicationUser AddedBy { get; set; }
        public Boolean IsDeleted { get; set; }
        public DateTime? DateDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; } = null;
        public string Token { get; set; } = null;
        public string DeleteReason { get; set; } = null;

        public EntityHelper()
        {
            DateAdded = DateTime.UtcNow;
            IsDeleted = false;
        }
    }
}