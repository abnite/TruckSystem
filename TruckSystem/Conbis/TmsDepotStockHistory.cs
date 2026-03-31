using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotStockHistory
    {
        public uint StockId { get; set; }
        public DateTime? StockDate { get; set; }
        public uint SessionContainerId { get; set; }
        public int GateInRecordId { get; set; }
        public int GateOutRecordId { get; set; }
        public uint? DepotId { get; set; }
        public uint? CellId { get; set; }
        public uint? DepotStatus { get; set; }
        public uint? StackStatus { get; set; }
        public DateTime? DevanStartDate { get; set; }
        public DateTime? DevanEndDate { get; set; }
        public DateTime? StuffStartDate { get; set; }
        public DateTime? StuffEndDate { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? VesselDepartureDate { get; set; }
    }
}
