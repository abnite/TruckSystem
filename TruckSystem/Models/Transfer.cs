using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class Transfer
    {
        [Key]
        public int TransferId { get; set; }
        public int FromTruckEntryId { get; set; }
        public int ToTruckEntryId { get; set; }
        //public int TruckEntryId { get;set; }
        //public TruckEntry TruckEntry { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        [Required(ErrorMessage = "Select Truck Arrival Date")]
        public DateTime DateTransferred { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string Reason { set; get; }

        public Transfer()
        {
            DateTransferred = DateTime.UtcNow;
        }
    }
}
