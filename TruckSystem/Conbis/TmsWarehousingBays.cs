using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsWarehousingBays
    {
        public int Dataid { get; set; }
        public int WarehouseOrderId { get; set; }
        public int Bayid { get; set; }
        public string Baylocation { get; set; }
        public string Notes { get; set; }
    }
}
