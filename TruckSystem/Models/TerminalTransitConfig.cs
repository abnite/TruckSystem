using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TerminalTransitConfig:EntityHelper
    {
        [Required]
        [Display(Name = "Origin Terminal")]
        public int OriginTerminalId { get; set; }
        public Unit OriginTerminal { get; set; }
    
        [Required]
        [Display(Name = "Destination Terminal")]
        public int DestinationTerminalId { get; set; }
        public Unit DestinationTerminal { get; set; }
    
        [Required]
        [Display(Name = "Expected Hours")]
        [Range(0, 72, ErrorMessage = "Transit time must be between 0 and 72 hours")]
        public int ExpectedHours { get; set; }
    
        [Display(Name = "Buffer Time (mins)")]
        [Range(0, 240, ErrorMessage = "Buffer time must be between 0 and 240 minutes")]
        public int BufferMinutes { get; set; } = 30;
    
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    
        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    
        public string UpdatedBy { get; set; }
    }
}