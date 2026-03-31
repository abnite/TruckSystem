using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class ReferenceCodeListData
    {
        public int DataId { get; set; }
        public int? ListId { get; set; }
        public string GcnetCode { get; set; }
        public string UnipassCode { get; set; }
        public string DataDescription { get; set; }
        public bool? Deleted { get; set; }
    }
}
