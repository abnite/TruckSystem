using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsShipAgents
    {
        public uint AgentId { get; set; }
        public int? LineId { get; set; }
        public string AgentCode { get; set; }
        public string AgentName { get; set; }
        public uint? AgentStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
