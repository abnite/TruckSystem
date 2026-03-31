using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDepotTruckload
    {
        public uint TruckloadId { get; set; }
        public uint? DepotStockId { get; set; }
        public int? GateinSessioncontainerId { get; set; }
        public string DriverName { get; set; }
        public string DriverLicenseNumber { get; set; }
        public string VehicleRegistration { get; set; }
        public uint? TallyClerkId { get; set; }
        public uint? PlaceOfLoadingId { get; set; }
        public int? PlaceOfDischargeId { get; set; }
        public DateTime? DateLoadingStarted { get; set; }
        public DateTime? DateLoadingCompleted { get; set; }
        public string Remarks { get; set; }
        public int? TruckloadStatus { get; set; }
        public uint? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string AgentOperativeName { get; set; }
        public string AgentOperativeIdNo { get; set; }
        public bool? ToScan { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
