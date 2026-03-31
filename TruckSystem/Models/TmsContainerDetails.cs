using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsContainerDetails:EntityHelper
    {
        [Required(ErrorMessage = "Enter Container Number")]
        public string ContainerNo { get; set; }
        [Required(ErrorMessage = "Select container Size")]
        public int size { get; set; }
        [Required(ErrorMessage ="Select Arrival date")]
        public DateTime ExpectedDateArrival { get; set; }
        [Required(ErrorMessage ="Enter the Container SealNo")]
        public string SealNo { get; set; }

        public string GoodsDescription { get; set; } = null;
    }
}