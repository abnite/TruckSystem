using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.TruckAppointment.Admin
{
    public class SlotConfigViewModel
    {
        public Guid Id { get; set; }
        public System.TimeSpan DayStartTime { get; set; }
        public System.TimeSpan DayEndTime { get; set; }
        public int SlotDurationMinutes { get; set; }
        public int MaxTrucksPerSlot { get; set; }
        public int DaysInAdvance { get; set; }
        public bool AutoGenerateEnabled { get; set; }
        public string TerminalLocations { get; set; }
        public List<TerminalSelection> AllTerminals { get; set; }
    }

    public class TerminalSelection
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Selected { get; set; }
    }
}