using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsWarehousingOrders
    {
        public uint WarehouseOrderId { get; set; }
        public int ClearingAgentId { get; set; }
        public string DeliveryOrderNumber { get; set; }
        public DateTime? DeliveryOrderDate { get; set; }
        public DateTime? DeliveryOrderExpiry { get; set; }
        public string DeliveryOrderType { get; set; }
        public int? ReleaseInstructionId { get; set; }
        public string BoeNumber { get; set; }
        public string BlNumber { get; set; }
        public string ContainerNumber { get; set; }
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
        public decimal? ManifestedWt { get; set; }
        public int? ManifestedQty { get; set; }
        public decimal? ActualWt { get; set; }
        public int? ActualQty { get; set; }
        public int? ItemCondition { get; set; }
        public string ConditionRemarks { get; set; }
        public int? BayLocationId { get; set; }
        public string BayLocation { get; set; }
        public DateTime? DateIn { get; set; }
        public DateTime? DateOut { get; set; }
        public int? OrderStatus { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
        public int? TradeTypeId { get; set; }
    }
}
