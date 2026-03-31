using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace TruckSystem.Models
{
	public class WayBillMailRecipient
	{
        [Key]
        public int wayBillRecipientID { get; set; }
        [Required(ErrorMessage = "Enter First Name ")]
        public string First_Name { get; set; }
        [Required(ErrorMessage = "Enter Last Name ")]
        public string Last_Name { get; set; }
        [Required(ErrorMessage = "Enter Email ")]
        public string Email { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public WayBillMailRecipient()
		{
            DateCreated = DateTime.UtcNow;
		}
	}
}

