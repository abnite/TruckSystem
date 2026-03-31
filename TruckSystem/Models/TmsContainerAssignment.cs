using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsContainerAssignment:EntityHelper
    {
        [Required(ErrorMessage = "Select Container Number")]
        public int ContainerID { get; set; }
        public int SessionContainerID { get; set; }
        public int DeliveryOrderId { get; set; } 
        public string containerNo { get; set; }
        public int ContainerSize { get; set; }
        public int ShippingLineId { get; set; } 
        public string vesselName { get; set; }
        public string voyageNumber { get; set; }
        public string VoyageRotation { get; set; }
        public DateTime VesselArrivalDate { get; set; }
        public DateTime GateinDate { get;set; }
       // public ContainerDetail ContainerDetail { get; set; }     
        [Required(ErrorMessage = "Select Truck Number")]
        public Guid TmsTruckEntryId { get; set; }
        public TmsTruckEntry TmsTruckEntry { get; set; }
        [Required(ErrorMessage = "Select Container Loading Status")]
        public string ContainerLoadingSatus { get; set; }
        [Required(ErrorMessage = "Select Date Loaded")]
        public string Trasnsferstatus { get; set; } = string.Empty;
        public string uploadedContainerId { get; set; }
        public string SealNumber { get; set; }=string.Empty;

        public TmsContainerAssignment()
        {
           
        }
    }
}
