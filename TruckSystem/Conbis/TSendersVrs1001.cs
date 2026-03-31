using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TSendersVrs1001
    {
        public int DataId { get; set; }
        public int? LineId { get; set; }
        public int? TerminalId { get; set; }
        public string MessageSenderId { get; set; }
        public sbyte? LineStatus { get; set; }
        public DateTime Entrydate { get; set; }
        public DateTime? Lastupdate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
