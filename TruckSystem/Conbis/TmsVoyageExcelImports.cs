using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVoyageExcelImports
    {
        public uint ImportId { get; set; }
        public uint? VoyageId { get; set; }
        public string WorkbookType { get; set; }
        public string Agency { get; set; }
        public string AgencyCode { get; set; }
        public string ShippingLine { get; set; }
        public string VesselName { get; set; }
        public string VesselCode { get; set; }
        public string VoyageReference { get; set; }
        public string EstimatedArrival { get; set; }
        public string EstimatedDeparture { get; set; }
        public string PrevPort { get; set; }
        public string NextPort { get; set; }
        public string SendersContactNumber { get; set; }
        public string SendersContactEmail { get; set; }
        public DateTime? ImportDate { get; set; }
        public uint? ImportStatus { get; set; }
        public string SourceFile { get; set; }
    }
}
