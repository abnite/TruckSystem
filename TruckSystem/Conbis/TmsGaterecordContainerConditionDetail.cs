using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsGaterecordContainerConditionDetail
    {
        public uint DetailId { get; set; }
        public uint? ConditionId { get; set; }
        public uint? ContainerSectionId { get; set; }
        public uint? DamageTypeId { get; set; }
        public uint? DamageSeverityId { get; set; }
        public string DetailNotes { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
