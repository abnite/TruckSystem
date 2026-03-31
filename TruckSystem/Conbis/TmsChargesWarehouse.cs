using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesWarehouse
    {
        public uint ChargeId { get; set; }
        public uint ChargesSheetId { get; set; }
        public string ChargeCode { get; set; }
        public decimal RentDays1Tons { get; set; }
        public decimal RentDays2Tons { get; set; }
        public decimal RentDays3Tons { get; set; }
        public string SunAccountCode { get; set; }
        public string CargoType { get; set; }
        public string VehicleType { get; set; }
        public uint? Deleted { get; set; }
        public DateTime LastUpdate { get; set; }
        public int CurrencyId { get; set; }
        public int RentFreeDays { get; set; }
        public int? TradeTypeId { get; set; }
    }
}
