using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class Driver
    {
        [Key]
        public int DriverID { get; set; }
        [Required(ErrorMessage = "Enter First Name")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Enter Last Name")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Enter License Number")]
        public string LicenseNo { get; set; }
        [Required(ErrorMessage = "Select License Expiring Date")]
        public DateTime LicenseExpireDate { get; set; }
        [Required(ErrorMessage = "Select Nationality")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }
        public Driver()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
