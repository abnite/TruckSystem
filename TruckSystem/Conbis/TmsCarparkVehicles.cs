using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCarparkVehicles
    {
        public uint CarparkVehicleId { get; set; }
        public int CarparkOrderId { get; set; }
        public string ChassisNumber { get; set; }
        public int? VehicleTypeId { get; set; }
        public string VehicleMake { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleColor { get; set; }
        public int? Drivable { get; set; }
        public int? Accidented { get; set; }
        public int? RightHandDrive { get; set; }
        public int? DeliveryTypeId { get; set; }
        public string VcrNumber { get; set; }
        public string KeyNumber { get; set; }
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public int? VehicleStatus { get; set; }
        public DateTime? DateIn { get; set; }
        public DateTime? DateOut { get; set; }
        public string PeDescription { get; set; }
        public int? PeWeight { get; set; }
        public int? PeQuantity { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
