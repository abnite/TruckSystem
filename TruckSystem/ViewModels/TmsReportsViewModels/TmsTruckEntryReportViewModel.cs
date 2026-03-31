using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTruckEntryReportViewModel
    {
        [Display(Name = "Entry Date From")]
        public DateTime? EntryDateFrom { get; set; }
    
        [Display(Name = "Entry Date To")]
        public DateTime? EntryDateTo { get; set; }
    
        [Display(Name = "Terminal")]
        public int? TerminalId { get; set; }
    
        [Display(Name = "Status")]
        public EntryStatus? Status { get; set; }
    
        [Display(Name = "Truck Number")]
        public string TruckNumber { get; set; }
    
        [Display(Name = "Interchange No")]
        public string InterchangeNo { get; set; }
    
        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }
    
        // Pagination properties
        public int PageSize { get; set; } = 20;
        public int PageIndex { get; set; } = 1;
    
        // Results
        public ApplicationClass.PaginatedList<TruckEntryReportItem> Results { get; set; }
    }
    
    public class TruckEntryReportItem
    {
        public Guid EntryId { get; set; }
        public DateTime EntryDate { get; set; }
        public string TruckNumber { get; set; }
        public string Terminal { get; set; }
        public string Status { get; set; }
        public string InterchangeNo { get; set; }
        public string DriverName { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public string LastActivityType { get; set; }
        public int ActivityCount { get; set; }
    }
}