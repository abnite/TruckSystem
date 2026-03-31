using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class PasswordResetViewModel
    {
        [DataType(DataType.Password)]
        [Remote(action: "password", controller: "Validation", AdditionalFields = "OldPassword", ErrorMessage = "Current password is no correct")]
        [Required(ErrorMessage = "Enter Current Password"), Display(Name = "Old Password")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Enter New Password"), Display(Name = "New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [NotMapped]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Enter Confirm Password"), Display(Name = "Confirm Password")]
        [Compare("NewPassword", ErrorMessage = "Password do not match")]
        public string ConfirmPassword { get; set; }
    }
}
