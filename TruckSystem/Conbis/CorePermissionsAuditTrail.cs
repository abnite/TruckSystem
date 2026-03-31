using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CorePermissionsAuditTrail
    {
        public uint AuditId { get; set; }
        public DateTime? AuditDate { get; set; }
        public uint? AuditUser { get; set; }
        public uint? UserId { get; set; }
        public uint? FeatureTypeId { get; set; }
        public uint? FeatureId { get; set; }
        public string UpdateType { get; set; }
    }
}
