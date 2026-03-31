using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models
{
    public class Truck
    {
        [Key]
        public int TruckId {set;get;}
        [Required(ErrorMessage = "Enter Truck Number")]
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        [Required(ErrorMessage = "Enter Axle Type")]
        public string AxleType { get; set; }
        [Required(ErrorMessage = "Select Truck Arrival Date")]
        public int UnitID { get; set; }
        public Unit Unit { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateArrival { get; set; }
        public DateTime? DateDeparture { get; set; }
        public bool status { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }
        public Truck()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
