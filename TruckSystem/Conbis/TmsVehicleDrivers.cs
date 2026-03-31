using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVehicleDrivers
    {
        public uint VehicleDriverId { get; set; }
        public string DriverId { get; set; }
        public string DriverName { get; set; }
        public uint? VehicleDriverStatus { get; set; }
        public int? TruckingCompanyId { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
