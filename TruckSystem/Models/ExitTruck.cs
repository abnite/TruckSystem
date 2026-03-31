using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class ExitTruck
    {
        [Key]
        public int ExitTruckID { get; set; }
        [Required]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
       // [Required(ErrorMessage = "Select Truck Exit Date")]
        public DateTime DateExit { get; set; }
        //[Required(ErrorMessage = "Enter Way Bill No")]
        [Remote(action: "ValidateGetWayBillNo", controller: "Validation", AdditionalFields = "WayBillNo", ErrorMessage = "Invalid WayBill No")]
        public string WayBillNo { get; set; }
        public string InterchangeNo { get; set; }
        public string ReleaseInstruction { get; set; }
        public string ContainerCondition { get; set; }
        public bool status { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public ApplicationUser IntechangeAddedBy { get; set; }
        public string InterchangeToken { get; set; }
        public DateTime InterchangeAddedDate { get; set; }
        public ExitTruck()
        {
            DateCreated = DateTime.UtcNow;
        }

    }
}
