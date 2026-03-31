using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiTUserAccessLevel
    {
        public int DataId { get; set; }
        public int? HdrId { get; set; }
        public string SDescription { get; set; }
        public uint? IAdd { get; set; }
        public uint? IEdit { get; set; }
        public uint? IDelete { get; set; }
        public uint? ISend { get; set; }
        public uint? ILoad { get; set; }
        public uint? IPrint { get; set; }
        public uint? IReset { get; set; }
        public uint? IActivate { get; set; }
        public uint? ISavePermision { get; set; }
    }
}
