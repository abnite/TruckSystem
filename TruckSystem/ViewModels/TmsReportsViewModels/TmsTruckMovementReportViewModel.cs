using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTruckMovementReportViewModel
    {
        // Filter properties
        [Display(Name = "From Date")]
        public DateTime? FromDate { get; set; }
    
        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }
    
        [Display(Name = "Terminal")]
        public int? TerminalId { get; set; }
    
        [Display(Name = "Truck Number")]
        public string TruckNumber { get; set; }
    
        [Display(Name = "Show Only Completed")]
        public bool OnlyCompleted { get; set; } = true;
    
        // Pagination properties
        public int PageSize { get; set; } = 20;
        public int PageIndex { get; set; } = 1;
    
        // Results
        public ApplicationClass.PaginatedList<TruckMovementReportItem> Results { get; set; }
    }
    
    public class TruckMovementReportItem
    {
        public string TruckNumber { get; set; }
        public string InterchangeNo { get; set; }
        public string OriginTerminal { get; set; }
        public DateTime OriginEntryTime { get; set; }
        public DateTime OriginExitTime { get; set; }
        public string TimeInOriginTerminal { get; set; }
        public string DestinationTerminal { get; set; }
        public DateTime? DestinationEntryTime { get; set; }
        public string TimeToDestination { get; set; }
        public string Status { get; set; }
    }
    
    public class MovementProjection
    {
        public bool IsEntry { get; set; }
        public string TruckNumber { get; set; }
        public string InterchangeNo { get; set; }
        public string Terminal { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public string Status { get; set; }
        public TmsTruckEntry Entry { get; set; }
        public TmsExitTruck Exit { get; set; }
    }
}