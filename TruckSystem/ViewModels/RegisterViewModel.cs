using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Enter Username"), Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Select Role"), Display(Name = "Role")]
        public string Roles { get; set; }

        [Required(ErrorMessage = "Enter User email Address"), Display(Name = "Email Address"), EmailAddress]
        public string EmailAddress { get; set; }
        [Required(ErrorMessage = "Enter First Name"), Display(Name = "First Name")]
        public string FirstName { get; set; }
        //[Required, Display(Name = "Last Name")]
        [Required(ErrorMessage = "Enter Last Name"), Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Select User Location"), Display(Name = "Location")]
        public int Location { get; set; }
    }
}
