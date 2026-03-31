using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesCopy
    {
        public uint ChargeId { get; set; }
        public uint ChargesSheetId { get; set; }
        public int ChargesDefinitionId { get; set; }
        public string ChargeCode { get; set; }
        public decimal ChargeRateContainer { get; set; }
        public decimal ChargeRateTons { get; set; }
        public string SunAccountCode { get; set; }
        public uint ContainerSizeId { get; set; }
        public uint ContainerTypeId { get; set; }
        public uint DeliveryModeId { get; set; }
        public uint TradeTypeId { get; set; }
        public uint ImdgCodeId { get; set; }
        public uint OogStatus { get; set; }
        public uint FeStatus { get; set; }
        public uint PercentageDone { get; set; }
        public uint Deleted { get; set; }
        public DateTime LastUpdate { get; set; }
        public int CurrencyId { get; set; }
    }
}
