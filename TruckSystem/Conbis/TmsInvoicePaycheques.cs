using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoicePaycheques
    {
        public uint PaychequeId { get; set; }
        public int PaymentId { get; set; }
        public uint BankId { get; set; }
        public string ChequeNumber { get; set; }
        public decimal ChequeAmount { get; set; }
    }
}
