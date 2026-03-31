using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TruckSystem.ViewModels
{
    public class TmsExitTruckViewModel
    {
        public Guid TruckEntryId { get; set; }

        [Required(ErrorMessage = "Exit Date is required")]
        [DataType(DataType.Date)]
        public DateTime ExitDate { get; set; }

        [Required(ErrorMessage = "Exit Status is required")]
        public string ExitStatus { get; set; } // "Empty" or "Loaded"
        
        public string InterchangeNo { get; set; }
        
        public string DestinationTerminal { get; set; }
        
        public bool IsTerminalT3 { get; set; }
        public bool DestinationTerminalRequired { get; set; }
        
        public List<SelectListItem> TerminalOptions { get; set; }
    }
}