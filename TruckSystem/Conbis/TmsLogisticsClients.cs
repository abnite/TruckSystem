using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsLogisticsClients
    {
        public uint ClientId { get; set; }
        public int ClientObjectId { get; set; }
        public int ClientObjectType { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
