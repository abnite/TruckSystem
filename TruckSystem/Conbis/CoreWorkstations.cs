using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreWorkstations
    {
        public uint WorkstationId { get; set; }
        public string WorkstationName { get; set; }
        public uint? WorkstationType { get; set; }
        public string Description { get; set; }
        public string MacAddress { get; set; }
        public bool? WorkstationStatus { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? BuiltIn { get; set; }
    }
}
