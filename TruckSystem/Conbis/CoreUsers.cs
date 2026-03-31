using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreUsers
    {
        public uint UserId { get; set; }
        public string Username { get; set; }
        public string UserPassword { get; set; }
        public uint? EmployeeId { get; set; }
        public uint? ProfileId { get; set; }
        public DateTime? PasswordExpiry { get; set; }
        public bool? UserStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Deleted { get; set; }
        public bool? BuiltIn { get; set; }
    }
}
