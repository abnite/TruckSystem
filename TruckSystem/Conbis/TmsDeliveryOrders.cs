using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDeliveryOrders
    {
        public uint DeliveryOrderId { get; set; }
        public int ClearingAgentId { get; set; }
        public string DeliveryOrderNumber { get; set; }
        public DateTime? DeliveryOrderDate { get; set; }
        public DateTime? DeliveryOrderExpiry { get; set; }
        public string DeliveryOrderType { get; set; }
        public int? ReleaseInstructionId { get; set; }
        public string BoeNumber { get; set; }
        public string BlNumber { get; set; }
        public string RotationNumber { get; set; }
        public string GoodsDescription { get; set; }
        public string Marks { get; set; }
        public string Declarant { get; set; }
        public string Consignee { get; set; }
        public string Importer { get; set; }
        public string VesselName { get; set; }
        public string VoyageNumber { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public DateTime? DepartureDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string AgencyPersonName { get; set; }
        public string RiskLevel { get; set; }
        public string FinalDonumbr { get; set; }
    }
}
