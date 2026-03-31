using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceDetails
    {
        public uint InvoiceDetailId { get; set; }
        public uint? InvoiceId { get; set; }
        public string InvoiceItemRef { get; set; }
        public uint? SessionContainerId { get; set; }
        public string Narration { get; set; }
        public uint? ChargeId { get; set; }
        public uint? Quantity { get; set; }
        public uint? ChargeTypeId { get; set; }
        public decimal? ChargeRate { get; set; }
        public uint? VatCodeId { get; set; }
        public decimal? VatRate { get; set; }
        public decimal? NhilRate { get; set; }
        public decimal GetfRate { get; set; }
        public decimal CovidRate { get; set; }
    }
}
