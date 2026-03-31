using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCustomers
    {
        public uint CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string SunAccountCode { get; set; }
        public string Fax { get; set; }
        public decimal? CreditLimit { get; set; }
        public uint? CustomerStatus { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
