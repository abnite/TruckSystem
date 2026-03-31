using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class CorePickLists
    {
        public uint ListId { get; set; }
        public string ListName { get; set; }
        public bool? Editable { get; set; }
    }
}
