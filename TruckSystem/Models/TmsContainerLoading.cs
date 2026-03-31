using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsContainerLoading:EntityHelper
    {
        [Required(ErrorMessage = "Select Container Number")]
        [ForeignKey("TmsContainerDetailsId")]
        public TmsContainerDetails TmsContainerDetails { get; set; }
        public DateTime? GateinDate { get;set; }  
        [Required(ErrorMessage = "Select Truck Number")]
        [ForeignKey("TmsTruckEntryId")]
        public TmsTruckEntry TmsTruckEntry { get; set; }
        [Required(ErrorMessage = "Select Container Loading Status")]
        public string ContainerLoadingSatus { get; set; }
    
        [Required(ErrorMessage = "Select Date Loaded")]
        public DateTime DateLoaded { get; set; }
        public string Trasnsferstatus { get; set; } = string.Empty;
    }
}