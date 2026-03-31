using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsClearingAgents
    {
        public uint ClearingAgentId { get; set; }
        public string ClearingAgentCode { get; set; }
        public string ClearingAgentName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public uint? ClearingAgentStatus { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
