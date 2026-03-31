using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsWarehouseHistory
    {
        public int HistoryId { get; set; }
        public uint? WarehouseOrderId { get; set; }
        public string BlNumber { get; set; }
        public string Action { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ActionType { get; set; }
        public int? SessionId { get; set; }
        public string ActionBy { get; set; }
    }
}
