using System;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.Models
{
	public class OutstandingDays
	{
        [Key]
        public int OutstandingDaysId { get; set; }
        [Required]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        
        public int DaysSpent { get; set; }
        public int Outstanding { get; set; }
        //[Remote(action: "CheckDayspaid", controller: "Validation", AdditionalFields = "DaysPaid,PayableDays")]
        public int DaysPaid { get; set; }
        // [Required(ErrorMessage = "Invoice Number")]
        [Remote(action: "CheckInvoice", controller: "Validation", AdditionalFields = "InvoiceNo,DaysPaid")]
        public string InvoiceNo { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public OutstandingDays()
		{
            DateCreated = DateTime.UtcNow;
		}
	}
}

