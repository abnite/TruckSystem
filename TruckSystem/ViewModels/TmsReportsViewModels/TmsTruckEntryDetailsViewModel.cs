using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTruckEntryDetailsViewModel
    {
        public Guid Id { get; set; }
        public string TruckNumber { get; set; }
        public string Terminal { get; set; }
        public DateTime EntryDate { get; set; }
        public string Status { get; set; }
        public string InterchangeNo { get; set; }
        public string DriverName { get; set; }
        public List<ActivityViewModel> Activities { get; set; }
    }
    
    public class ActivityViewModel
    {
        public string Type { get; set; }
        public DateTime DateTime { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}