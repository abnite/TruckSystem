using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreAuditTrailCopy
    {
        public uint AuditId { get; set; }
        public DateTime? AuditDate { get; set; }
        public uint? SessionId { get; set; }
        public string UpdateType { get; set; }
        public string ObjectType { get; set; }
        public uint? ObjectId { get; set; }
        public string ObjectDataBefore { get; set; }
        public string ObjectDataAfter { get; set; }
    }
}
