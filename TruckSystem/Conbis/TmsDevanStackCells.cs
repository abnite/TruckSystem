using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDevanStackCells
    {
        public uint CellId { get; set; }
        public uint StackId { get; set; }
        public uint CellColumn { get; set; }
        public uint CellRow { get; set; }
        public uint SessionContainerId { get; set; }
        public uint? CellStatus { get; set; }
    }
}
