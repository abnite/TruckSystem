using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels
{
    public class TmsAssignContainerViewModel
    {
        public Guid TruckId { get; set; }
        public string TruckNo { get; set; }
        
        public int ContainerId { get; set; } 
        public int Size { get; set; }
        public string LoadingType { get; set; }
        public DateTime GateInDate { get; set; }
        public int SessionContainerId { get; set; }
        public int DeliveryOrderId { get; set; }
        public int ShippingId { get; set; }
        public string vesselName { get; set; }
        public string voyageNumber { get; set; }
        public string VoyageRotation { get; set; }
        public DateTime VesselArrivalDate { get; set; }

        [Required(ErrorMessage = "Container number is required")]
        [Display(Name = "Container Number")]
        public string ContainerNo { get; set; }
        
        public string uploadedContainerId { get; set; }

        public List<ContainerSearchResult> SearchResults { get; set; }
        public List<AssignedContainer> AssignedContainers { get; set; }
    }

    public class ContainerSearchResult
    {
        public string ContainerNo { get; set; }
        public int ContainerId { get; set; }
        public int Size { get; set; }
        public DateTime GateInDate { get; set; }
        public int SessionContainerId { get; set; }
        public int DeliveryOrderId { get; set; }
        public string uploadedContainerId { get; set; }
        public int ShippingId { get; set; }
        public string vesselName { get; set; }
        public string voyageNumber { get; set; }
        public string VoyageRotation { get; set; }
        public DateTime VesselArrivalDate { get; set; }
    }

    public class AssignedContainer
    {
        public Guid AssignmentId { get; set; }
        public string ContainerNo { get; set; }
        public int ContainerSize { get; set; }
        public string LoadingStatus { get; set; }
        public DateTime DateLoaded { get; set; }
        public string AddedBy { get; set; }
    }
}
