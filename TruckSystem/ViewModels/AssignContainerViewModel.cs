using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class AssignContainerViewModel
    {
        [Required]
        public string ContainerNo { get; set; }
        public int TruckID { get; set; }
    }
}
