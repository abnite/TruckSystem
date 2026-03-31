using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesDefinition
    {
        public int ChargesDefinitionId { get; set; }
        public int ChargesSheetId { get; set; }
        public string ChargesDefinitionName { get; set; }
        public int ContainerSize { get; set; }
        public int ContainerType { get; set; }
        public int? FeStatus { get; set; }
        public int Oog { get; set; }
        public int Imdg { get; set; }
        public int TradeType { get; set; }
        public int PercentageDone { get; set; }
        public int DeliveryType { get; set; }
        public string ChargeType { get; set; }
        public int Deleted { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
