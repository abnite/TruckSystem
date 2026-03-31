using System;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTransitTruckViewModel
    {
        public TmsExitTruck ExitRecord { get; set; }
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        public string DepartureTerminal { get; set; }
        public DateTime DepartureTime { get; set; }
        public string InterchangeNo { get; set; }
        public string DestinationTerminal { get; set; }
        public TimeSpan TransitTime => DateTime.Now - DepartureTime;
    }
}