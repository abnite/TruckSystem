using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class Country
    {
        [Key]
        public int CountryID { get; set; }
        [Required(ErrorMessage ="Please Enter Country Name")]
        public string CountryName{get;set;}
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }
        public Country()
        {
            DateCreated = DateTime.UtcNow;
        }

    }
}
