using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreActions
    {
        public uint ActionId { get; set; }
        public string ActionName { get; set; }
        public uint? FeatureId { get; set; }
        public uint? ActionOrder { get; set; }
        public uint? ActionStatus { get; set; }
    }
}
