using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsTerminalOperator
    {
        public uint DataId { get; set; }
        public int TerminalId { get; set; }
        public string TerminalName { get; set; }
        public int? OperatorId { get; set; }
        public string OperatorName { get; set; }
        public int? DefaultValue { get; set; }
        public int Deleted { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
