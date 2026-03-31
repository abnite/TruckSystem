using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceWaivers
    {
        public uint WaiverId { get; set; }
        public int? InvoiceId { get; set; }
        public uint? WaiverStatus { get; set; }
        public decimal? WaiverAmount { get; set; }
        public DateTime? WaiverDate { get; set; }
        public string WaiverRemarks { get; set; }
        public uint? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
