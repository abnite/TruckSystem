using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsInvoiceTruckTrips
    {
        public uint InvoiceTripId { get; set; }
        public uint? InvoiceId { get; set; }
        public uint? TruckTripId { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
