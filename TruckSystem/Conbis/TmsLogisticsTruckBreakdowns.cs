using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsLogisticsTruckBreakdowns
    {
        public uint DataId { get; set; }
        public int? JobTruckId { get; set; }
        public string BreakdownLocation { get; set; }
        public string DamageReport { get; set; }
        public DateTime? StopTime { get; set; }
        public DateTime? ResumedTime { get; set; }
        public DateTime? ReportedTime { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
