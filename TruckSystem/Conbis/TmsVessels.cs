using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVessels
    {
        public uint VesselId { get; set; }
        public string VesselCode { get; set; }
        public string VesselName { get; set; }
        public uint? CountryId { get; set; }
        public uint? VesselTypeId { get; set; }
        public uint? VesselStatus { get; set; }
        public int? RegistryPortId { get; set; }
        public decimal? LengthOverAll { get; set; }
        public decimal? NetTonnage { get; set; }
        public decimal? GrossTonnage { get; set; }
        public decimal? DeadWeightTonnage { get; set; }
        public uint? YearBuilt { get; set; }
        public string ImoNumber { get; set; }
        public uint? TeuCapacity { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
