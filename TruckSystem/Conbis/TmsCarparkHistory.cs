using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkHistory
    {
        public int HistoryId { get; set; }
        public uint? CarparkVehicleId { get; set; }
        public int? CarparkOrderId { get; set; }
        public string BlNumber { get; set; }
        public string Action { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ActionType { get; set; }
        public int? SessionId { get; set; }
        public string ActionBy { get; set; }
        public string ChassisNumber { get; set; }
        public string KeyNumber { get; set; }
    }
}
