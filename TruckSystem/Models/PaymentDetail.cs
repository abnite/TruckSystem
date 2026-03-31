using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class PaymentDetail
    {

        [Key]
        public int PaymentID { get; set; }
        [Required]
        public double PaymentAmount { get; set; }
        [Required]
        public int TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        public int Paiddays { get; set; }
        [Required]
        public int ChargeID { get; set; }
        public ExtraDaysCharge ExtraDaysCharge { get; set; }
        public bool status { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }
        public PaymentDetail()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
