using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsTradeTypes
    {
        public uint TradeTypeId { get; set; }
        public string TradeTypeCode { get; set; }
        public string TradeTypeName { get; set; }
        public uint? HandlingCodeId { get; set; }
        public uint? TradeTypeStatus { get; set; }
        public uint? RentFreeDays { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
