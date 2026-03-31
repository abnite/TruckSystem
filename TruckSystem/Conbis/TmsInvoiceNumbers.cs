using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceNumbers
    {
        public uint InvoiceGroupId { get; set; }
        public uint? InvoiceYear { get; set; }
        public uint? InvoiceMonth { get; set; }
        public uint? InvoiceCount { get; set; }
    }
}
