using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsIcds
    {
        public uint IcdId { get; set; }
        public string IcdCode { get; set; }
        public string IcdName { get; set; }
        public uint? IcdStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
