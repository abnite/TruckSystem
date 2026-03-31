using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TPiClients
    {
        public int ClientId { get; set; }
        public int? ClearingAgentId { get; set; }
        public string ClientCode { get; set; }
        public string ClientName { get; set; }
        public string PostalAdd { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public string EmailAdd1 { get; set; }
        public string EmailAdd2 { get; set; }
        public string EmailAdd3 { get; set; }
        public string Website { get; set; }
        public decimal? TotalDeposit { get; set; }
        public decimal? AccountBal { get; set; }
        public decimal? ChargeRate { get; set; }
        public DateTime? EntryDate { get; set; }
        public int? Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
