using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotExtraActivity
    {
        public uint ActivityId { get; set; }
        public uint DepotStockId { get; set; }
        public int SessionContainerId { get; set; }
        public int ChargeId { get; set; }
        public decimal? ChargeFactor { get; set; }
        public string ActivityRemarks { get; set; }
        public DateTime? ActivityDate { get; set; }
        public uint? ActivityStatus { get; set; }
        public int? InvoiceId { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
