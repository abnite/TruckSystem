using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVoyages
    {
        public uint VoyageId { get; set; }
        public string VoyageReference { get; set; }
        public string RotationNumber { get; set; }
        public uint? VesselId { get; set; }
        public uint? AgentId { get; set; }
        public decimal? ArrivalDraft { get; set; }
        public decimal? GrossTonnage { get; set; }
        public uint? VoyageStatusId { get; set; }
        public DateTime? EstimatedArrival { get; set; }
        public DateTime? ActualArrival { get; set; }
        public DateTime? EstimatedDeparture { get; set; }
        public DateTime? ActualDeparture { get; set; }
        public uint? PrevPortId { get; set; }
        public uint? NextPortId { get; set; }
        public uint? EntryStatus { get; set; }
        public DateTime? EntryDate { get; set; }
        public string GcnetJobNumber { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? GateOpen { get; set; }
        public DateTime? GateClose { get; set; }
        public string DischargeFrom { get; set; }
        public string DischargeTo { get; set; }
    }
}
