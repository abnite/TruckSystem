using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class UpdateUser:IdentityUser
    {
        //[Required(ErrorMessage = "Enter First Name"), Display(Name = "First Name")]
        //public string FirstName { get; set; }
        ////[Required, Display(Name = "Last Name")]
        //[Required(ErrorMessage = "Enter Last Name"), Display(Name = "Last Name")]
        //public string LastName { get; set; }
        //[Required(ErrorMessage = "Select User Location"), Display(Name = "Location")]
        //public int Location { get; set; }
    }
}
