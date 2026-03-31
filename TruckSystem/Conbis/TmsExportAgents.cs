using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsExportAgents
    {
        public uint ExportAgentId { get; set; }
        public string ExportAgentCode { get; set; }
        public string ExportAgentName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public uint? ExportAgentStatus { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
