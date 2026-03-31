using System;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.ViewModels
{
    public class UnarrivedTruckSearchVM
    {
        [Display(Name = "Truck Number")]
        public string TruckNumber { get; set; }
    
        [Display(Name = "From Date")]
        public DateTime? FromDate { get; set; } = DateTime.UtcNow.AddDays(-7);
    
        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; } = DateTime.UtcNow;
    
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 30;
    }
}