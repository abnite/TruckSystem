using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVehicles
    {
        public uint VehicleId { get; set; }
        public string VehicleNumber { get; set; }
        public string Description { get; set; }
        public uint? VehicleTypeId { get; set; }
        public uint? VehicleStatus { get; set; }
        public int? TruckingCompanyId { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
