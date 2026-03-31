using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class ExtraDaysCharge
    {
        [Key]
       public int ChargeID { get; set; }
        [Required]
       public int Amount { get; set; }
       public Boolean status { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
      
        public DateTime? DateDeleted { get; set; }

        public ExtraDaysCharge()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
