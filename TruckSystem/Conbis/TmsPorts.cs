using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsPorts
    {
        public uint PortId { get; set; }
        public string PortCode { get; set; }
        public string PortName { get; set; }
        public uint? PortStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
