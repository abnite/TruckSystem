using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesHaulage
    {
        public uint ChargeId { get; set; }
        public uint ChargesSheetId { get; set; }
        public string ChargeCode { get; set; }
        public string ChargeItem { get; set; }
        public string ChargeItemSize { get; set; }
        public decimal ChargeRateContainer { get; set; }
        public decimal ChargeRateTons { get; set; }
        public int ClientId { get; set; }
        public int PolId { get; set; }
        public int PodId { get; set; }
        public string SunAccountCode { get; set; }
        public int Deleted { get; set; }
        public DateTime LastUpdate { get; set; }
        public int CurrencyId { get; set; }
    }
}
