using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TmsExitTruck:EntityHelper
    {
        [Required]
        [ForeignKey("TmsTruckEntryId")]
        public Guid? TmsTruckEntryId { get; set; }
        public TmsTruckEntry TmsTruckEntry { get; set; } 
    
      //  [Required(ErrorMessage = "Select Truck Exit Date")]
        public DateTime? DateExit { get; set; }
   
        public string InterchangeNo { get; set; }
        public string ExitStatus { get; set; }
        
        public string DestinationTerminal { get; set; }
        public bool Exited { get; set; }

        public ApplicationUser DestinationAddedBy { get; set; } = null;
        public DateTime? DestinationAddedDate{ get; set; }

    }
}