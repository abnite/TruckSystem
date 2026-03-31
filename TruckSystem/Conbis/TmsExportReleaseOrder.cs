using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsExportReleaseOrder
    {
        public uint ReleaseOrderId { get; set; }
        public DateTime ReleaseOrderDate { get; set; }
        public int AgentId { get; set; }
        public string BookingNumber { get; set; }
        public string BookingInstruction { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
