using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsPaymentAddonInfo
    {
        public int DataId { get; set; }
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public string Payer { get; set; }
        public string PayerContact { get; set; }
        public int PaymentModeId { get; set; }
        public string PaymentModeCode { get; set; }
        public string PaymentModeName { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public string Teller { get; set; }
        public string Narrative { get; set; }
        public string TransactionId { get; set; }
        public int BankId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string TransactionSource { get; set; }
    }
}
