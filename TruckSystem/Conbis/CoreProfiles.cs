using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreProfiles
    {
        public uint ProfileId { get; set; }
        public string ProfileName { get; set; }
        public bool? ProfileStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Deleted { get; set; }
    }
}
