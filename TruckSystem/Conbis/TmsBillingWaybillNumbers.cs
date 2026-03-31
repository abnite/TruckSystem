using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsBillingWaybillNumbers
    {
        public uint WaybillGroupId { get; set; }
        public uint? WaybillYear { get; set; }
        public uint? WaybillMonth { get; set; }
        public uint? WaybillCount { get; set; }
        public string LocationCode { get; set; }
    }
}
