using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDevanStacks
    {
        public uint StackId { get; set; }
        public uint? DepotId { get; set; }
        public string StackCode { get; set; }
        public uint? StackColumns { get; set; }
        public int? StackRows { get; set; }
        public uint? StackStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
