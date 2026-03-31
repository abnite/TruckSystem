using System;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TransitDashboardViewModel
    {
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        public string OriginTerminal { get; set; }
        public string DestinationTerminal { get; set; }
        public DateTime DepartureTime { get; set; }
        public TimeSpan TransitDuration { get; set; }
        public TimeSpan ExpectedDuration { get; set; }
        public string Status { get; set; }
        public TimeSpan DelayDuration { get; set; }
        public string InterchangeNo { get; set; }
        
        public string TransitDurationDisplay { get; set; }
        public string ExpectedDurationDisplay { get; set; }
        public string DelayDurationDisplay { get; set; }
    }
}