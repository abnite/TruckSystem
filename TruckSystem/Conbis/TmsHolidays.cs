using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsHolidays
    {
        public uint HolidayId { get; set; }
        public string HolidayName { get; set; }
        public DateTime? HolidayDate { get; set; }
        public uint? HolidayStatus { get; set; }
        public DateTime? LastUpdate { get; set; }
        public uint? Deleted { get; set; }
    }
}
