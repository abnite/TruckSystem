using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsTCodes
    {
        public uint TCodeId { get; set; }
        public uint? TCodeTypeId { get; set; }
        public string TCode { get; set; }
        public string TCodeName { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
