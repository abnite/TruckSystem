using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsShippingLines
    {
        public uint LineId { get; set; }
        public string LineCode { get; set; }
        public string LineName { get; set; }
        public uint? LineStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
