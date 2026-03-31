using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsBillingWaybillBls
    {
        public int WaybillBlId { get; set; }
        public uint? InvoiceId { get; set; }
        public uint? WaybillId { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string BlNumber { get; set; }
        public string DoNumber { get; set; }
    }
}
