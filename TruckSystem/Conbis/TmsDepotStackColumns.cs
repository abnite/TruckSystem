using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotStackColumns
    {
        public uint StackColumnId { get; set; }
        public uint StackId { get; set; }
        public uint ColumnNo { get; set; }
        public uint? RowOrientation { get; set; }
        public uint? ColumnSpan { get; set; }
    }
}
