using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiMessaging
    {
        public int DataId { get; set; }
        public int MessageId { get; set; }
        public int MessageType { get; set; }
        public int? TransferId { get; set; }
        public uint SessionContainerId { get; set; }
        public uint? ExcelContainerId { get; set; }
        public uint? ContainerId { get; set; }
        public string ContainerNumber { get; set; }
        public string IsoCode { get; set; }
        public uint? SocStatus { get; set; }
        public uint? FullStatus { get; set; }
        public string Vgm { get; set; }
        public string BlNumber { get; set; }
        public string SealNumber1 { get; set; }
        public string SealNumber2 { get; set; }
        public uint? TradeTypeId { get; set; }
        public int? RecipientId { get; set; }
        public uint? ShippingLineId { get; set; }
        public uint? AgentId { get; set; }
        public int TerminalId { get; set; }
        public int TerminalOperatorId { get; set; }
        public uint GateRecordId { get; set; }
        public uint? GateRecordTypeId { get; set; }
        public DateTime? GateRecordDate { get; set; }
        public uint? ConditionStatus { get; set; }
        public string BookingNumber { get; set; }
        public string InterchangeWbNumber { get; set; }
        public int? TruckingCompanyId { get; set; }
        public string DriverId { get; set; }
        public string DriverName { get; set; }
        public string VehicleNumber { get; set; }
        public uint? VoyageId { get; set; }
        public int? VesselId { get; set; }
        public string VesselName { get; set; }
        public string ImoNumber { get; set; }
        public string VoyageReference { get; set; }
        public string LastPort { get; set; }
        public string NextPort { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public int? DepotId { get; set; }
        public string UnhReference { get; set; }
        public string ControlReference { get; set; }
        public DateTime LastUpdate { get; set; }
        public int SendStatus { get; set; }
        public DateTime? SendDate { get; set; }
        public int? Deleted { get; set; }
    }
}
