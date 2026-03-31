using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsContainerReposition
    {
        public uint RecordId { get; set; }
        public DateTime? RecordDate { get; set; }
        public DateTime? ActivityDate { get; set; }
        public uint? SessionContainerId { get; set; }
        public uint? PreviousCellId { get; set; }
        public uint? NewCellId { get; set; }
    }
}
