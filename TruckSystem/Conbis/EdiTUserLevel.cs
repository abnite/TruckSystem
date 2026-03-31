using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiTUserLevel
    {
        public uint DataId { get; set; }
        public string SType { get; set; }
        public string SHdrDesc { get; set; }
        public int? IStatus { get; set; }
    }
}
