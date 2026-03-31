using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsSessionContainers
    {
        public uint SessionContainerId { get; set; }
        public int ContainerId { get; set; }
        public uint? ExcelContainerId { get; set; }
        public uint? ShippingLineId { get; set; }
        public uint? AgentId { get; set; }
        public uint? TradeTypeId { get; set; }
        public uint? DeliveryTypeId { get; set; }
        public uint? PackingCodeId { get; set; }
        public uint? ImdgCodeId { get; set; }
        public uint? OogStatus { get; set; }
        public uint? FullStatus { get; set; }
        public decimal? TonnageWeightMetric { get; set; }
        public decimal? TonnageFreight { get; set; }
        public string SealNumber1 { get; set; }
        public string SealNumber2 { get; set; }
        public int TerminalOperatorId { get; set; }
        public int TerminalId { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
