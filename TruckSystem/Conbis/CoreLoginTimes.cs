using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreLoginTimes
    {
        public uint ProfileId { get; set; }
        public uint DayId { get; set; }
        public bool? DayStatus { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
