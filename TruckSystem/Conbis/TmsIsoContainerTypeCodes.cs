using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsIsoContainerTypeCodes
    {
        public uint ContainerTypeId { get; set; }
        public string ContainerTypeCode { get; set; }
        public uint? AnalysisCodeId { get; set; }
        public string Description { get; set; }
        public string DescAbbreviation { get; set; }
        public int? ContainerTypeStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public int? Deleted { get; set; }
    }
}
