using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVoyageCoLoaders
    {
        public ulong ColoadId { get; set; }
        public long VoyageId { get; set; }
        public long AgentId { get; set; }
        public long LineId { get; set; }
        public uint Deleted { get; set; }
    }
}
