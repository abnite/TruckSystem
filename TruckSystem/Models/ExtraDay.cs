using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class ExtraDay
    {
        [Key]
        public int ExtraDayID { get; set; }
        [Required]
        public int TruckId { get; set; }
        public Truck Truck { get; set; }
        [Required]
        public int WaiverID { get; set; }
        [Required]
        public int PaidDays { get; set; }
        public DateTime paymentDate { get; set; }
        public string Token { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public ExtraDay()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
