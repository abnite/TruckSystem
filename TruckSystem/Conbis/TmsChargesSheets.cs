using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsChargesSheets
    {
        public uint ChargesSheetId { get; set; }
        public string ChargesSheetName { get; set; }
        public DateTime SheetStartDate { get; set; }
        public DateTime? SheetEndDate { get; set; }
        public uint SheetStatus { get; set; }
    }
}
