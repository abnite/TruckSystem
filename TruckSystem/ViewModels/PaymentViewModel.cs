using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;

namespace TruckSystem.ViewModels
{
    public class PaymentViewModel
    {
        [Required]
        public string TruckNo { get; set; }
        public int TruckEntryID { get; set; }
        public float paymentAmount { get; set; }
        public int paidDays { get; set; }
        public int rateID { get; set; }
        public ApplicationUser CreatedBy { get; set; }
    }
}
