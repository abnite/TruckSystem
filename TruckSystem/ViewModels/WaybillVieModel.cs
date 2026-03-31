using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class WaybillVieModel
    {
        [Required]
        public string WayBillNo { get; set; }
        [Required]
        [Remote("CheckWayBillAvailability", controller: "Validation", AdditionalFields = "WayBillNoCheck", ErrorMessage = "WayBill Does Not Exist")]

        public string WayBillNoCheck { get; set; }
    }
}
