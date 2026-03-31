using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models
{
    public class ContainerDetail
    {
        [Key]
        public int ContainerID { get; set; }
        public int ConID { get; set; }
        [Required(ErrorMessage = "Enter Container Number")]
        public string ContainerNo { get; set; }
        [Required(ErrorMessage = "Select container Size")]
        public int size { get; set; }
      //  [Required(ErrorMessage = "Enter Vessel Name")]
       // public string VesselName { get; set; }
      //  [Required(ErrorMessage = "Enter Delivery Truck Number")]
      //  public string DeliveringTruckNo { get; set; }
      //  public bool status { get; set; }
        [Required(ErrorMessage ="Select Arrival date")]
        public DateTime DateArrival { get; set; }
        //public DateTime? DateUnstuffing { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public string DeleteReason { get; set; }
        public ApplicationUser CreatedBy { get; set; }
      //  [Required(ErrorMessage = "Select Location")]
        //public int UnitID { get; set; }
        //public Unit Unit { get; set; }
        public ContainerDetail()
        {
            DateCreated = DateTime.UtcNow;
        }

    }
}
