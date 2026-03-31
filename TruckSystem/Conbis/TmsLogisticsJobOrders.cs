using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsLogisticsJobOrders
    {
        public uint JobOrderId { get; set; }
        public string JobNumber { get; set; }
        public DateTime? JobOrderDate { get; set; }
        public int? JobType { get; set; }
        public int? JobStatus { get; set; }
        public int? ClientId { get; set; }
        public int? QtyRequested { get; set; }
        public int? LoadingPointId { get; set; }
        public int? DischargePointId { get; set; }
        public string Mileage { get; set; }
        public string ClientReference { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
