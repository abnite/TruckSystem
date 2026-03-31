using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsWarehouseItemRelocation
    {
        public int Dataid { get; set; }
        public int WarehouseOrderId { get; set; }
        public int PreviousBayid { get; set; }
        public string PreviousBaylocation { get; set; }
        public int NewBayid { get; set; }
        public string NewBaylocation { get; set; }
        public DateTime RelocationDate { get; set; }
    }
}
