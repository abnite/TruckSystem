using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class Waiver
    {
        [Key]
        public int WaiverID { get; set; }
        [Required]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        public int WaitingID { get; set; }
        public WaitingArea WaitingArea { get; set; }
        public int UnitID { get; set; }
        public Unit Unit { get; set; }
        [Required]
        [RegularExpression("([1-9][0-9]*)", ErrorMessage = "Number must be a Greater than 0")]
        public int WaivedDays { get; set; }
        public string Token { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public string Reason { get; set; }
        
        public Waiver()
        {
            DateCreated = DateTime.UtcNow;
        }

    }
}
