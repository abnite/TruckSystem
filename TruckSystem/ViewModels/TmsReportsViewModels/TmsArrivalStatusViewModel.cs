using System;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsArrivalStatusViewModel
    {
        public bool HasArrived { get; set; }
        public TmsTruckEntry ArrivalEntry { get; set; }
        public TmsExitTruck ExitRecord { get; set; }
        public string InterchangeNo { get; set; }
        public TimeSpan TransitTime => HasArrived 
            ? ArrivalEntry.DateArrival - ExitRecord.DateExit.Value 
            : DateTime.Now - ExitRecord.DateExit.Value;
    }
}