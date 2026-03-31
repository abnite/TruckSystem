using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels
{
    public class BulkWaiverViewModel
    {
        // IDs of the WaitingArea rows you want to waive
        public List<int> SelectedWaitingIds { get; set; }

        // Common inputs:
        [Range(1, int.MaxValue)]
        public int WaivedDays { get; set; }

        [Required, StringLength(500)]
        public string Reason { get; set; }
        
        public BulkWaiverViewModel()
        {
            SelectedWaitingIds=new List<int>();
        }
    }
   
}