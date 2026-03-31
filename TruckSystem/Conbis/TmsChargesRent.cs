using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesRent
    {
        public uint ChargeId { get; set; }
        public uint ChargesSheetId { get; set; }
        public string ChargeCode { get; set; }
        public decimal RentDays1Container { get; set; }
        public decimal RentDays2Container { get; set; }
        public decimal RentDays3Container { get; set; }
        public decimal RentDays1Tons { get; set; }
        public decimal RentDays2Tons { get; set; }
        public decimal RentDays3Tons { get; set; }
        public string SunAccountCode { get; set; }
        public uint ContainerSizeId { get; set; }
        public uint TradeTypeId { get; set; }
        public int ImdgCodeId { get; set; }
        public uint? Deleted { get; set; }
        public DateTime LastUpdate { get; set; }
        public int CurrencyId { get; set; }
        public int RentFreeDays { get; set; }
    }
}
