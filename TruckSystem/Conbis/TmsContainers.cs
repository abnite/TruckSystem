using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsContainers
    {
        public int ContainerId { get; set; }
        public string ContainerNumber { get; set; }
        public uint? ContainerTypeId { get; set; }
        public uint? ContainerSizeId { get; set; }
        public uint? SocStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
