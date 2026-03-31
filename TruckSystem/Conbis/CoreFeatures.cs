using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreFeatures
    {
        public uint FeatureId { get; set; }
        public string FeatureName { get; set; }
        public uint? ModuleId { get; set; }
        public uint? FeatureOrder { get; set; }
        public bool? FeatureStatus { get; set; }
        public string FeatureObjectName { get; set; }
        public string FeatureObjectAssembly { get; set; }
        public bool? Admin { get; set; }
        public string FeatureApplication { get; set; }
    }
}
