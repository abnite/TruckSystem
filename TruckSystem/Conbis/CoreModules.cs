using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreModules
    {
        public uint ModuleId { get; set; }
        public string ModuleName { get; set; }
        public uint? ModuleOrder { get; set; }
        public bool? ModuleStatus { get; set; }
        public string ModuleApplication { get; set; }
    }
}
