using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class DeleteViewModel
    {
        [Required(ErrorMessage = "Enter Delete Reason")]
        public string DeleteReason { get; set; }
    }
}
