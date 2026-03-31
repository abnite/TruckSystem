using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreCompany
    {
        public uint CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string PostalAddress { get; set; }
        public string OfficeAddress { get; set; }
        public string EmailAddress { get; set; }
        public string TelephoneNumber { get; set; }
        public string CompanyRegistrationNumber { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
