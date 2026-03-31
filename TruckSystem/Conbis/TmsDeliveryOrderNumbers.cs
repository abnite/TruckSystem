using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDeliveryOrderNumbers
    {
        public uint DoGroupId { get; set; }
        public uint? DoYear { get; set; }
        public uint? DoMonth { get; set; }
        public uint? DoCount { get; set; }
    }
}
