using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models
{
    public class ContainerAssignment
    {
        [Key]
        public int AssignmentID { get; set; }
        [Required(ErrorMessage = "Select Container Number")]
        public int ContainerID { get; set; }
        public int SessionContainerID { get; set; }
        public int DeliveryOrderId { get; set; } 
        public string containerNo { get; set; }
        public int ContainerSize { get; set; }
        public DateTime GateinDate { get;set; }
       // public ContainerDetail ContainerDetail { get; set; }     
        [Required(ErrorMessage = "Select Truck Number")]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        [Required(ErrorMessage = "Select Container Loading Status")]
        public string ContainerLoadingSatus { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        [Required(ErrorMessage = "Select Date Loaded")]
        public DateTime DateLoaded { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string Trasnsferstatus { get; set; } = string.Empty;
        public ContainerAssignment()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
