using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsSpecificLineCharge
    {
        public int LineId { get; set; }
        public int ChargeId { get; set; }
        public int TradeTypeId { get; set; }
        public int ChargeTypeId { get; set; }
    }
}
