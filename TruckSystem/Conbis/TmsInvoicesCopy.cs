using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoicesCopy
    {
        public uint InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public uint? MainInvoiceId { get; set; }
        public uint? CustomerId { get; set; }
        public uint? DeliveryOrderId { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public uint? InvoiceTypeId { get; set; }
        public uint? InvoiceStatus { get; set; }
        public uint? PrintStatus { get; set; }
        public uint? PaymentStatus { get; set; }
        public uint? PaymentModeId { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PaymentReference { get; set; }
        public int? PaymentDeferred { get; set; }
        public int? DeferredBy { get; set; }
        public DateTime? DeferredOn { get; set; }
        public string DeferralRemarks { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? RequestedDate { get; set; }
        public uint? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? PostedBy { get; set; }
        public uint? Cancelled { get; set; }
        public uint? CancelledBy { get; set; }
        public DateTime? CancelledOn { get; set; }
        public string CancellationRemarks { get; set; }
        public uint? Recalled { get; set; }
        public uint? RecalledBy { get; set; }
        public DateTime? RecalledOn { get; set; }
        public string RecalledRemarks { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
