using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class WaitingArea
    {
        [Key]
        public int WaitingID { get; set; }
        [Required]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public int DaysSpent { get; set; }
        public int PayableDays { get; set; }
        [Remote(action: "CheckDayspaid", controller: "Validation", AdditionalFields = "DaysPaid,PayableDays")]
        public int DaysPaid { get; set; }
      //  [Required(ErrorMessage = "Invoice Number")]
      //  [Remote(action: "CheckInvoice", controller: "Validation", AdditionalFields = "InvoiceNo,DaysPaid")]
        public string InvoiceNo { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        public WaitingArea()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
