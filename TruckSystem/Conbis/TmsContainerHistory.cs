using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsContainerHistory
    {
        public int HistoryId { get; set; }
        public uint? SessionContainerId { get; set; }
        public int ContainerId { get; set; }
        public string ContainerNumber { get; set; }
        public string Action { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ActionType { get; set; }
        public int? SessionId { get; set; }
        public string ActionBy { get; set; }
    }
}
