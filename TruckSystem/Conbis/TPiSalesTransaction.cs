using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TPiSalesTransaction
    {
        public int DataId { get; set; }
        public int? ClientId { get; set; }
        public int? RequestId { get; set; }
        public string PiNumber { get; set; }
        public string PiFileName { get; set; }
        public DateTime? TransactionDate { get; set; }
        public decimal? ChargedAmt { get; set; }
        public sbyte? ReadStatus { get; set; }
    }
}
