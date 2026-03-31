using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsBillingWaybills
    {
        public uint WaybillId { get; set; }
        public string WaybillNumber { get; set; }
        public DateTime? WaybillDate { get; set; }
        public int MainWaybillId { get; set; }
        public uint? InvoiceId { get; set; }
        public string DriverName { get; set; }
        public string DriverLicenseNumber { get; set; }
        public string VehicleRegistration { get; set; }
        public uint? TallyClerkId { get; set; }
        public uint? PlaceOfLoadingId { get; set; }
        public int? PlaceOfDischargeId { get; set; }
        public DateTime? DateLoadingStarted { get; set; }
        public DateTime? DateLoadingCompleted { get; set; }
        public DateTime? DateVehicleExit { get; set; }
        public string Remarks { get; set; }
        public int? WaybillStatus { get; set; }
        public uint? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? PostedBy { get; set; }
        public DateTime? PostedOn { get; set; }
        public string AgentOperativeName { get; set; }
        public string AgentOperativeIdNo { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
