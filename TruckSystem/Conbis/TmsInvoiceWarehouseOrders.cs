using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceWarehouseOrders
    {
        public uint InvoiceWarehouseOrderId { get; set; }
        public uint? InvoiceId { get; set; }
        public uint? WarehouseOrderId { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
