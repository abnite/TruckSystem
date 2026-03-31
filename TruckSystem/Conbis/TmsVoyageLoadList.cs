using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVoyageLoadList
    {
        public uint VoyageContainerId { get; set; }
        public uint? VoyageId { get; set; }
        public uint? SessionContainerId { get; set; }
        public uint? VoyageContainerStatus { get; set; }
    }
}
