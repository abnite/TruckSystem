using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceCarparkVehicles
    {
        public uint InvoiceCarparkVehicleId { get; set; }
        public uint? InvoiceId { get; set; }
        public uint? CarparkVehicleId { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
