using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiTmsDepotTransfer
    {
        public uint TransferId { get; set; }
        public uint SessionContainerId { get; set; }
        public int GateInRecordId { get; set; }
        public int GateOutRecordId { get; set; }
        public uint? DepotId { get; set; }
        public uint? CellId { get; set; }
        public uint? DepotStatus { get; set; }
        public DateTime? TransferDate { get; set; }
        public uint? Deleted { get; set; }
        public int? SendStatus { get; set; }
        public DateTime? SendDate { get; set; }
        public string MessageReference { get; set; }
    }
}
