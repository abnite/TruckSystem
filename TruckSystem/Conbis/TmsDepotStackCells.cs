using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotStackCells
    {
        public uint CellId { get; set; }
        public uint StackId { get; set; }
        public uint CellColumn { get; set; }
        public uint CellRow { get; set; }
        public uint CellTier { get; set; }
        public uint? CellStatus { get; set; }
    }
}
