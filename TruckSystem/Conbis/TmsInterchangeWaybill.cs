using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInterchangeWaybill
    {
        public uint WaybillId { get; set; }
        public uint? WaybillTypeId { get; set; }
        public int? GateRecordId { get; set; }
        public string WaybillReference { get; set; }
        public DateTime? WaybillDate { get; set; }
        public uint? WaybillStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
