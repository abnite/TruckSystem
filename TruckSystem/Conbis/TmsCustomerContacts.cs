using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsCustomerContacts
    {
        public uint ContactId { get; set; }
        public uint? CustomerId { get; set; }
        public string ContactName { get; set; }
        public string Designation { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Extension { get; set; }
        public uint? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
