using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVatCodes
    {
        public uint VatCodeId { get; set; }
        public string VatCode { get; set; }
        public string VatCodeName { get; set; }
        public decimal? VatRate { get; set; }
        public decimal? NhilRate { get; set; }
        public decimal? GetfRate { get; set; }
        public decimal? CovidRate { get; set; }
        public int? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
