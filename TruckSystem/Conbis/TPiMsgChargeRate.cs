using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TPiMsgChargeRate
    {
        public int DataId { get; set; }
        public decimal? ChargeRate { get; set; }
        public DateTime? TransDate { get; set; }
        public int? IActive { get; set; }
    }
}
