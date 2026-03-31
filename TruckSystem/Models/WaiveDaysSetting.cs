using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class WaiveDaysSetting
    {
        [Key]
       public string WaiveDayID { get; set; }
        [Required]
       public int days { get; set; }
       public Boolean status { get; set; }
        public DateTime DateCreated { get; set; }
         public ApplicationUser CreatedBy { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
      
        public DateTime? DateDeleted { get; set; }

        public WaiveDaysSetting()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
