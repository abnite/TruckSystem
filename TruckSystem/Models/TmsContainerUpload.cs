using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsContainerUpload:EntityHelper
    {
        [Required]
        [MaxLength(100)]
        public string ShippingAgent { get; set; }
    
        [Required]
        [MaxLength(50)]
        public string CRN { get; set; } // 25HLC000046-0001 format from your sample
    
        [MaxLength(50)]
        public string MasterBOL { get; set; } // HLCUALY250224281 format
    
        [Required]
        [MaxLength(50)]
        public string ContainerNumber { get; set; } // DFSU1425240 format
    
        [MaxLength(10)]
        public string ContainerSize { get; set; } // 22G1, 45R1, etc.
    
        [MaxLength(50)]
        public string SealNumber { get; set; } // HLC2470227 format
    
        [MaxLength(20)]
        public string PlaceOfDeliveryCode { get; set; } // WTTMA1MPS3 format
    
        [MaxLength(100)]
        public string PlaceOfDeliveryName { get; set; } // MERIDIAN PORT SERVICES LIMITED
    
        public DateTime UploadDate { get; set; }
    
        [MaxLength(50)]
        public string Status { get; set; } // Uploaded, Processed, etc.

    }
}