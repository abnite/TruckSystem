using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreEmployees
    {
        public uint EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string Surname { get; set; }
        public string Firstname { get; set; }
        public string Othernames { get; set; }
        public bool? EmployeeStatus { get; set; }
        public bool? BuiltIn { get; set; }
        public DateTime? LastUpdate { get; set; }
        public bool? Deleted { get; set; }
    }
}
