using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TRecipientsLines
    {
        public int DataId { get; set; }
        public int? LineId { get; set; }
        public int? RecipientId { get; set; }
        public sbyte? RecipientStatus { get; set; }
        public DateTime? Lastupdate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
