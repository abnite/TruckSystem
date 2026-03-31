using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsDriverRegistration:EntityHelper
    {
        [Required(ErrorMessage = "Enter First Name")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Enter Last Name")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Enter License Number")]
        public string LicenseNo { get; set; }
        [Required(ErrorMessage = "Select License Expiring Date")]
        public DateTime? LicenseExpireDate { get; set; }
        [Required(ErrorMessage = "Select Nationality")]
        [ForeignKey("CountryID")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
        
    }
}