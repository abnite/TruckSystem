using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceContainersSplit
    {
        public uint InvoiceContainerId { get; set; }
        public uint? InvoiceId { get; set; }
        public uint? SessionContainerId { get; set; }
        public uint? WaybillId { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
