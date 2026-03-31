using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiTUsers
    {
        public int DataId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int? AccountStatus { get; set; }
        public int? LoggedIn { get; set; }
        public DateTime? LoggedDate { get; set; }
        public string ComputerName { get; set; }
        public string HighAccLevel { get; set; }
        public string AccessLevel { get; set; }
        public string SubAccessLevel { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNo { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
