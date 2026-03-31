using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreSessions
    {
        public uint SessionId { get; set; }
        public uint? UserId { get; set; }
        public DateTime? SessionStart { get; set; }
        public DateTime? SessionEnd { get; set; }
        public uint? SessionStatus { get; set; }
        public uint? WorkstationId { get; set; }
        public string WorkstationName { get; set; }
        public string WorkstationMac { get; set; }
    }
}
