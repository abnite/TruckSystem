using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreSecurityParameters
    {
        public uint ProfileId { get; set; }
        public uint? MinPasswordLength { get; set; }
        public uint? MaxPasswordLength { get; set; }
        public uint? PasswordExpiry { get; set; }
        public bool? UseSessionTimeout { get; set; }
        public uint? SessionTimeout { get; set; }
        public uint? LogonAttempts { get; set; }
        public bool? EnforceLoginTimes { get; set; }
        public bool? UseWorkstationRestriction { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
