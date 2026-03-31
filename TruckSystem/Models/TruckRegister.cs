using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TruckRegister
    {
        [Key]
        public int TruckID { get; set; }
        [Required(ErrorMessage = "Enter Truck Number")]
        [RegularExpression(@"[^\s]+", ErrorMessage = "Remove space from Truck No.")]
      //  [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "Remove space from Truck No.")]
        public string TruckNo { get; set; }
        [Required(ErrorMessage = "Select Country")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
        [Required(ErrorMessage = "Enter Axle Type")]
        public int AxleType { get; set; }
        public Boolean IsAvailable { get; set; }
      
        public string colour { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }

        public TruckRegister()
        {
            IsAvailable = true;
            DateCreated = DateTime.UtcNow;
        }

    }
}
