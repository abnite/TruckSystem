using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsIsoContainerSizeCodes
    {
        public uint ContainerSizeId { get; set; }
        public string ContainerSizeCode { get; set; }
        public decimal? Teu { get; set; }
        public uint? AnalysisCodeId { get; set; }
        public decimal? LengthMetric { get; set; }
        public string LengthImperial { get; set; }
        public decimal? HeightMetric { get; set; }
        public string HeightImperial { get; set; }
        public decimal? WidthMetric { get; set; }
        public string WidthImperial { get; set; }
        public uint? ContainerSizeStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
