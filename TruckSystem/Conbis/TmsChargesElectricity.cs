using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesElectricity
    {
        public uint ChargeId { get; set; }
        public uint ChargesSheetId { get; set; }
        public string ChargeCode { get; set; }
        public decimal ChargeRateContainer { get; set; }
        public decimal ChargeRateTons { get; set; }
        public string SunAccountCode { get; set; }
        public int ContainerSizeId { get; set; }
        public int TradeTypeId { get; set; }
        public string ChargeUnit { get; set; }
        public DateTime LastUpdate { get; set; }
        public int CurrencyId { get; set; }
        public int Deleted { get; set; }
    }
}
