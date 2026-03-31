using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepots
    {
        public uint DepotId { get; set; }
        public string DepotCode { get; set; }
        public string DepotName { get; set; }
        public uint? DepotStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
