using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TruckEntry
    {
        [Key]
        public int TruckEntryId { set; get; }
        [Required(ErrorMessage = "Select Truck")]
       // [Remote(action: "CheckTruckAvailability", controller: "Validation", AdditionalFields = "TruckID")]
        public int TruckID { get; set; }
        public TruckRegister TruckRegister { get; set; }
       // [Required(ErrorMessage = "Select Driver")]
       // [Remote(action: "ValidateLicense", controller: "Validation", AdditionalFields = "DriverID")]
        //[Remote("CheckDriverAvailability", AdditionalFields = "DriverID", ErrorMessage = "Driver Already Assign to a Truck in the Terminal", HttpMethod ="post")]
        public int DriverID { get; set; }
       public Driver Driver { get; set; }
        
        public int UnitID { get; set; }
        public Unit Unit { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        [Required(ErrorMessage = "Select Truck Arrival Date")]
        [Remote(action: "CheckArrivalDate", controller: "Validation", AdditionalFields = "DateArrival")]
        public DateTime DateArrival { get; set; }
        public string LoadStatus { get; set; }
        public bool status { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }
        public string InterchangeNo { get; set; }
        public string Arrive { get; set; }
        [Required] 
        public string LoadingType { get; set; } = null;
        public TruckEntry()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
