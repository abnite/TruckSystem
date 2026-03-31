using System;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class InterchangeListViewModel
    {
        public Guid InterchangeID { get; set; }
        public string InterchangeNo { get; set; }
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        public string UnitName { get; set; }
        public DateTime DateArrival { get; set; }
        public DateTime DateCreated { get; set; }
        public string InterchangeNumber { get; set; }
        public string LoadingType { get; set; }
        public string AddedBy { get; set; }
        public string ExitStatus { get; set; }
    }
}