using System;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models.MPS
{
    public class TruckVisitDetail
    {
        [Key]
        public int Id { get; set; }

        public string Unit { get; set; }
        public string Category { get; set; }
        public string ISOCode{ get; set; }
        public string FreightKind { get; set; }
        public string GroupCode { get; set; }
        public string VesselRotation { get; set; }
        public string VesselName { get; set; }
        public string VoyageNbr { get; set; }
        public string CallNbr { get; set; }
        public string DeliveryOrderNbr { get; set; }
        public string TruckVisitNumber { get; set; }
    
        public DateTime? ScanTime { get; set; }
        public DateTime? TerminalGateIn { get; set; }
        public DateTime? TerminalGateOut { get; set; }
        public DateTime? PortGateIn { get; set; }
        public DateTime? PortGateOut { get; set; }

        public string TruckLicense { get; set; }
        public string DriverName { get; set; }
        public string DriverLiense { get; set; }

        public string FileName { get; set; }
        public DateTime DateImported { get; set; } = DateTime.UtcNow;
    }
}