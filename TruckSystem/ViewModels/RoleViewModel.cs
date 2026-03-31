using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class RoleViewModel
    {
        [Required(ErrorMessage = "Select Role"), Display(Name = "Role")]
        public string Roles { get; set; }
        public string userName { get; set; }
    }
}
