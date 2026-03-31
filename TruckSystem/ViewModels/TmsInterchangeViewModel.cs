using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels
{
    public class TmsInterchangeViewModel
    {
        public Guid TruckId { get; set; }
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        public string DriverLicense { get; set; }
        public DateTime EntryDate { get; set; }
        public int AxelType { get; set; }
        public string LoadingType { get; set; }
        public string InterchangeNo { get; set; }
        public DateTime ExitDate { get; set; }
        public List<ContainerAssignmentDto> AssignedContainers { get; set; }
        public List<ContainerConditionDto> ContainerConditions { get; set; }
        public List<string> BLNumbers { get; set; } = new List<string>();
        public List<string> DONumbers { get; set; } = new List<string>();
        public List<string> GoodsDescriptions { get; set; } = new List<string>();
        public List<string> AgencyNames { get; set; } = new List<string>();
        public List<string> ShippingLine { get; set; } = new List<string>();
        public List<string> VesselName { get; set; } = new List<string>();
        public List<string> VoyageNumber { get; set; } = new List<string>();
        public List<string> VoyageRotation { get; set; } = new List<string>();
        public List<DateTime> VesselArrivalDate { get; set; } = new List<DateTime>();
        public string ErrorMessage { get; set; }
    }

    public class TmsInterchangeSearchModel
    {
        [Required] public string TruckNo { get; set; }
    }

    public class TmsAddInterchangeModel
    {
        [Required] [StringLength(50)] public string Destination { get; set; }

        [StringLength(20)] public string TruckBackNo { get; set; }

        [Phone] [StringLength(15)] public string DriversPhoneNo { get; set; }

        [StringLength(20)] public string SealNo { get; set; }

        [StringLength(50)] public string ShippingLineReferenceNo { get; set; }
        public Guid TruckId { get; set; }
        public List<string> BLNumbers { get; set; }
        public List<string> DONumbers { get; set; }
        public List<string> GoodsDescriptions { get; set; }
        public List<string> AgencyNames { get; set; }
    }

    public class ContainerAssignmentDto
    {
        public string ContainerNo { get; set; }
        public int Size { get; set; }
        public string LoadingStatus { get; set; }
        public DateTime DateLoaded { get; set; }
        public string SerialNo { get; set; }
        public string AddedBy { get; set; }
    }

    public class ContainerConditionDto
    {
        public string ContainerNo { get; set; }
        public string Condition { get; set; }
        public string DamagePart { get; set; }
        public DateTime? DateAdded { get; set; }
        public string AddedBy { get; set; }
    }

    public class ContainerDetailsDto
    {
        public List<string> BLNumbers { get; set; } = new List<string>();
        public List<string> DONumbers { get; set; } = new List<string>();
        public List<string> GoodsDescriptions { get; set; } = new List<string>();
        public List<string> AgencyNames { get; set; } = new List<string>();
        public List<string> ShippingLine { get; set; } = new List<string>();
        public List<string> VesselName { get; set; } = new List<string>();
        public List<string> VoyageNumber { get; set; } = new List<string>();
        public List<string> VoyageRotation { get; set; } = new List<string>();
        public List<DateTime> VesselArrivalDate { get; set; } = new List<DateTime>();
        
    }
}