using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsDynamicsHeader
    {
        public int HeaderId { get; set; }
        public string Description { get; set; }
        public string Date { get; set; }
        public string Amount { get; set; }
        public int? Status { get; set; }
        public int? Delete { get; set; }
    }
}
