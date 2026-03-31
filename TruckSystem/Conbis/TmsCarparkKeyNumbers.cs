using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkKeyNumbers
    {
        public uint KeyGroupId { get; set; }
        public uint? KeyYear { get; set; }
        public uint? KeyMonth { get; set; }
        public uint? KeyCount { get; set; }
    }
}
