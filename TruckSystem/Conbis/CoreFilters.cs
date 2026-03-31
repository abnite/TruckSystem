using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CoreFilters
    {
        public uint FilterId { get; set; }
        public string ObjectName { get; set; }
        public string SourceView { get; set; }
        public string DefaultSortField { get; set; }
        public string DefaultSortOrder { get; set; }
        public string DateFilterField { get; set; }
    }
}
