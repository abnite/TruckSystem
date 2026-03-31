using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkVcrInventory
    {
        public int DataId { get; set; }
        public int VcrId { get; set; }
        public int CarparkVehicleId { get; set; }
        public int InventoryId { get; set; }
        public int DamageId { get; set; }
        public int SeverityId { get; set; }
        public string Remarks { get; set; }
        public int Deleted { get; set; }
    }
}
