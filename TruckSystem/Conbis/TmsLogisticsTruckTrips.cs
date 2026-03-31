using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsLogisticsTruckTrips
    {
        public uint DataId { get; set; }
        public int? JobTruckId { get; set; }
        public string CargoType { get; set; }
        public string CargoDescription { get; set; }
        public string ContainerNumber { get; set; }
        public string Isocode { get; set; }
        public string ContainerNumber2 { get; set; }
        public string Isocode2 { get; set; }
        public int? ContainerSize { get; set; }
        public int? LoadingPointId { get; set; }
        public int? DischargePointId { get; set; }
        public string Shift { get; set; }
        public int? DriverId { get; set; }
        public DateTime? EntryDate { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
