using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkVcr
    {
        public int VcrId { get; set; }
        public int CarparkVehicleId { get; set; }
        public string VcrNumber { get; set; }
        public string Remarks { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
