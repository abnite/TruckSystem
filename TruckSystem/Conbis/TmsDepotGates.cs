using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotGates
    {
        public uint GateId { get; set; }
        public uint? DepotId { get; set; }
        public string GateCode { get; set; }
        public string GateName { get; set; }
        public uint? GateStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
