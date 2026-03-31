using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models.Appointments
{
    public class SlotConfiguration:EntityHelper
    {
        public TimeSpan DayStartTime { get; set; } = TimeSpan.FromHours(0);
        public TimeSpan DayEndTime { get; set; } = new TimeSpan(23, 59, 59);
        [Range(30, 24*60)]
        public int SlotDurationMinutes { get; set; } = 120;
    
        [Range(1, 1000)]
        public int MaxTrucksPerSlot { get; set; } = 300;
    
        [Range(1, 365)]
        public int DaysInAdvance { get; set; } = 14;
    
        public bool AutoGenerateEnabled { get; set; } = true;
        
        [Display(Name = "Terminal Locations")]
        public string TerminalLocations { get; set; } // Comma-separated list
        
        [NotMapped]
        [Display(Name = "Select Terminals")]
        public string[] TerminalLocationsArray
        {
            get => !string.IsNullOrEmpty(TerminalLocations) 
                ? TerminalLocations.Split(',',StringSplitOptions.RemoveEmptyEntries) 
                : Array.Empty<string>();
            set => TerminalLocations = (value?.Any() == true)
                ? string.Join(",", value)
                : "";
        }

    }
}