using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsGaterecordArchive
    {
        public uint GateRecordId { get; set; }
        public DateTime? GateRecordDate { get; set; }
        public uint? GateRecordTypeId { get; set; }
        public uint? GateId { get; set; }
        public int? DepotId { get; set; }
        public int? SessionContainerId { get; set; }
        public uint? VehicleId { get; set; }
        public uint? TruckingCompanyId { get; set; }
        public string DriverName { get; set; }
        public string DriverId { get; set; }
        public string Consignee { get; set; }
        public uint? VoyageId { get; set; }
        public string ExternalReference { get; set; }
        public uint? GateRecordStatus { get; set; }
        public int? VesselId { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
