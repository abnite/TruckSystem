using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CorePickListData
    {
        public uint DataId { get; set; }
        public uint? ListId { get; set; }
        public string DataCode { get; set; }
        public string DataDescription { get; set; }
        public bool? DataStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Deleted { get; set; }
    }
}
