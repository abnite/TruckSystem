using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkLocations
    {
        public uint LocationId { get; set; }
        public uint? DepotId { get; set; }
        public string LocationCode { get; set; }
        public uint? LocationColumns { get; set; }
        public int? LocationRows { get; set; }
        public uint? LocationStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
