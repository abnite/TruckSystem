using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsGaterecordContainerCondition
    {
        public uint ConditionId { get; set; }
        public uint? GateRecordId { get; set; }
        public DateTime? ConditionDate { get; set; }
        public uint? AssessorId { get; set; }
        public string ConditionNotes { get; set; }
        public uint? ConditionStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
