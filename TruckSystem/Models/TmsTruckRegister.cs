using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsTruckRegister:EntityHelper
    {
        [Required(ErrorMessage = "Enter Truck Number")]
        [RegularExpression(@"[^\s]+", ErrorMessage = "Remove space from Truck No.")]
        public string TruckNo { get; set; }
       // [Required(ErrorMessage = "Select Country")]
        [ForeignKey("CountryID")]
        public int CountryID { get; set; }
        public Country Country { get; set; }
      //  [Required(ErrorMessage = "Enter Axle Type")]
        public int AxleType { get; set; }
        public Boolean IsAvailable { get; set; }
      
        public string colour { get; set; }
        
        public string CompanyName { get; set; }
        public string TinNumber{get;set;}

        public TmsTruckRegister()
        {
            IsAvailable = true;
        }
    }
}