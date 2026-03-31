using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreProfilesPermissions
    {
        public uint ProfileId { get; set; }
        public uint FeatureId { get; set; }
        public uint FeatureTypeId { get; set; }
        public bool? PermissionStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
