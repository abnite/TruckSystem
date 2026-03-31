using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTruckExitReportViewModel
    {
        [Display(Name = "Exit Date From")]
        public DateTime? ExitDateFrom { get; set; }
    
        [Display(Name = "Exit Date To")]
        public DateTime? ExitDateTo { get; set; }
    
        [Display(Name = "Terminal")]
        public string Terminal { get; set; }
    
        [Display(Name = "Exit Status")]
        public string ExitStatus { get; set; } // "Loaded" or "Empty"
    
        [Display(Name = "Truck Number")]
        public string TruckNumber { get; set; }
    
        [Display(Name = "Interchange Number")]
        public string InterchangeNo { get; set; }
    
        [Display(Name = "Destination Terminal")]
        public string DestinationTerminal { get; set; }
    
        // Results
        public List<TruckExitReportItem> Results { get; set; } = new List<TruckExitReportItem>();
    }
    
    public class TruckExitReportItem
    {
        public Guid TruckEntryId { get; set; }
        public DateTime ExitDate { get; set; }
        public string TruckNumber { get; set; }
        public string Terminal { get; set; }
        public string ExitStatus { get; set; }
        public string InterchangeNo { get; set; }
        public string DestinationTerminal { get; set; }
        public string DriverName { get; set; }
        public string ContainerNumbers { get; set; }
    }

}