using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkLocationCells
    {
        public uint CellId { get; set; }
        public uint LocationId { get; set; }
        public uint CellColumn { get; set; }
        public uint CellRow { get; set; }
        public uint VehicleId { get; set; }
        public uint? CellStatus { get; set; }
    }
}
