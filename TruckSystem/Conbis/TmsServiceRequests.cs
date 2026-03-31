using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsServiceRequests
    {
        public int Pkid { get; set; }
        public string ServiceRequestNo { get; set; }
        public string DoNo { get; set; }
        public string RequestDt { get; set; }
        public string AgentName { get; set; }
        public string RiskLevelColor { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? IntProcessed { get; set; }
        public string ProcessStatus { get; set; }
    }
}
