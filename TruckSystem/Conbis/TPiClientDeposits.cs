using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TPiClientDeposits
    {
        public int DataId { get; set; }
        public int? ClientId { get; set; }
        public decimal? AmtReceived { get; set; }
        public string PaidBy { get; set; }
        public string ReceivedBy { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int? ICancel { get; set; }
        public DateTime? TransDate { get; set; }
    }
}
