using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsContainerScheduleHistory
    {
        public long ScheduleId { get; set; }
        public int SessionContainerId { get; set; }
        public int InvoiceId { get; set; }
        public int ClearingAgentId { get; set; }
        public int ScheduleStatus { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public int StackingArea { get; set; }
        public int? ContainerPosition { get; set; }
        public string ScheduleTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdate { get; set; }
        public DateTime? RequestedDate { get; set; }
        public string ContainerNumber { get; set; }
        public string IsoCode { get; set; }
        public string ContainerSize { get; set; }
        public string ShipmentType { get; set; }
        public string InvoiceNumber { get; set; }
        public string ClearingAgent { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string GoodsDescription { get; set; }
        public string GdsLocation { get; set; }
        public string ReleaseInstruction { get; set; }
        public string TradeType { get; set; }
        public string RiskLevel { get; set; }
        public int? FeStatus { get; set; }
        public string BlNumber { get; set; }
        public string BoeNumber { get; set; }
    }
}
