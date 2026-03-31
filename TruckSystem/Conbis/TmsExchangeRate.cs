using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsExchangeRate
    {
        public uint RateId { get; set; }
        public int CurrencyId { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime RateDate { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
