using System;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models.MPS
{
    public class VesselActivityReport
    {
        [Key]
        public int Id { get; set; }

        public string IBCarrierName { get; set; }
        public string IBVoyage { get; set; }
        public string OBCarrierName { get; set; }
        public string OBVoyage { get; set; }
        public string Unit { get; set; }
        public string Line { get; set; }
        public string Category { get; set; }
        public string ISOCode { get; set; }
        public string FreightKind { get; set; }
        public bool IsOOG { get; set; }
        public bool IsHazardous { get; set; }
        public string IMONumber { get; set; }
        public bool IsReefer { get; set; }
        public string TempInC { get; set; }
        public string GrossWeight { get; set; }
        public string POL { get; set; }
        public string POD { get; set; }

        public DateTime? DischargeTime { get; set; }
        public DateTime? LoadedTime { get; set; }

        public string FileName { get; set; }
        public DateTime DateImported { get; set; } = DateTime.UtcNow;
    }

}