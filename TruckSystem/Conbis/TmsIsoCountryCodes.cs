using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsIsoCountryCodes
    {
        public uint CountryId { get; set; }
        public string CountryAlpha2Code { get; set; }
        public string CountryAlpha3Code { get; set; }
        public uint? CountryNumericCode { get; set; }
        public string CountryName { get; set; }
        public uint? CountryStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
