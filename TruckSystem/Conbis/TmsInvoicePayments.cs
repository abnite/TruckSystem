using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoicePayments
    {
        public uint PaymentId { get; set; }
        public int? InvoiceId { get; set; }
        public uint? CustomerId { get; set; }
        public string ReceiptNumber { get; set; }
        public uint? PaymentStatus { get; set; }
        public decimal? PaymentAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public uint? PaymentModeId { get; set; }
        public uint? BankId { get; set; }
        public string ChequeNumber { get; set; }
        public decimal? ChequeAmount { get; set; }
        public decimal? CashAmount { get; set; }
        public decimal? DebitAccAmount { get; set; }
        public decimal? DebitAccBalance { get; set; }
        public int? PrintStatus { get; set; }
        public uint? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
