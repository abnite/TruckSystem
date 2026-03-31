using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsTruckGates
    {
        public int TruckGateId { get; set; }
        public int GateId { get; set; }
        public int DepotId { get; set; }
        public int VehicleId { get; set; }
        public string DriverName { get; set; }
        public string DriverId { get; set; }
        public DateTime GateInDate { get; set; }
        public DateTime? GateOutDate { get; set; }
        public int GateStatus { get; set; }
        public int InvoiceId { get; set; }
        public int InvoiceDetailId { get; set; }
        public int SessionId { get; set; }
        public string Remarks { get; set; }
        public DateTime LastUpdate { get; set; }
        public int Deleted { get; set; }
    }
}
