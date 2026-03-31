using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TTempPasswords
    {
        public int Userid { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
