using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsReceiptNumbers
    {
        public uint ReceiptGroupId { get; set; }
        public uint? ReceiptYear { get; set; }
        public uint? ReceiptMonth { get; set; }
        public uint? ReceiptCount { get; set; }
    }
}
