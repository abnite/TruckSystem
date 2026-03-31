using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class ExitTruckViewModel
    {
        [Required]
        public string TruckNo { get; set; }
        [Required]
        [Remote(action: "ValidateGetWayBillNo", controller: "Validation", AdditionalFields = "WayBillNo", ErrorMessage = "Invalid WayBill No")]
        public string WayBillNo { get; set; }
        
        public List<WaitingArea> WaitingAreaDetails { get; set; }
        public List<WaitingArea> AllTrucksInWaitingArea { get; set; }
        public List<Waiver> WaiverDetails { get; set; }
        
        public ApplicationClass.PaginatedList<Waiver> PaginatedWaiverDetails { get; set; }
        public List<DateTime> Holidays { get; set; }
        public string SearchTerm { get; set; }
        public string[] SelectedTruckNos { get; set; } = Array.Empty<string>();
        public List<string> AvailableTruckNos { get; set; } = new List<string>();
    }
}
