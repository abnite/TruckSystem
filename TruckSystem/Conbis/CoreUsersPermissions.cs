using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreUsersPermissions
    {
        public uint UserId { get; set; }
        public uint FeatureId { get; set; }
        public uint FeatureTypeId { get; set; }
        public bool? PermissionStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
