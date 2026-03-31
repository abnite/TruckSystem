using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiTUserlog
    {
        public uint LogId { get; set; }
        public DateTime? Login { get; set; }
        public DateTime? Logout { get; set; }
        public uint? Userid { get; set; }
        public string CompName { get; set; }
    }
}
