using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsLogisticsTrucks
    {
        public uint JobTruckId { get; set; }
        public int? JobOrderId { get; set; }
        public int? VehicleId { get; set; }
        public int? DayDriverId { get; set; }
        public int? NightDriverId { get; set; }
        public int? TruckStatus { get; set; }
        public string CargoType { get; set; }
        public string CargoDescription { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? EntryDate { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
