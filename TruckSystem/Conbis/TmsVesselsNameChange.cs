using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVesselsNameChange
    {
        public uint TransactionId { get; set; }
        public uint? VesselId { get; set; }
        public string PrevVesselName { get; set; }
        public string NewVesselName { get; set; }
        public DateTime? TransactionDate { get; set; }
        public DateTime? EntryDate { get; set; }
    }
}
