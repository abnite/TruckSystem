using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TSendersVrs1002
    {
        public int DataId { get; set; }
        public int? RecipientId { get; set; }
        public int? DepotId { get; set; }
        public string MessageSenderId { get; set; }
        public DateTime? Lastupdate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
