using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkVcrAccessories
    {
        public int DataId { get; set; }
        public int VcrId { get; set; }
        public int CarparkVehicleId { get; set; }
        public int AccessoryId { get; set; }
        public int Quantity { get; set; }
        public int? DamageId { get; set; }
        public int? SeverityId { get; set; }
        public string Remarks { get; set; }
        public int Deleted { get; set; }
    }
}
