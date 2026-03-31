using System.ComponentModel.DataAnnotations;
using TruckSystem.ViewModels.Dtos;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class InvoiceSearchViewModel
    {
        [Required(ErrorMessage = "Invoice number is required")]
        [Display(Name = "Invoice Number")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Invoice number must be between 5-20 characters")]
        public string InvoiceNumber { get; set; }
        public InvoiceDetailsDto InvoiceDetails { get; set; }
    }
}