using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter User Name"), Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Enter Password"), DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
