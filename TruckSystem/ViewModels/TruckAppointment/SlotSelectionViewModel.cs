using System.Collections.Generic;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class SlotSelectionViewModel
    {
        public string InvoiceNumber { get; set; }
        public string ScheduleDate { get; set; }
        public string Terminal { get; set; }
        public string CustomerName { get; set; }
        
        public string CustomerEmail { get; set; }
        public List<SlotViewModel> AvailableSlots { get; set; } = new List<SlotViewModel>();
        public List<TruckViewModel> CustomerTrucks { get; set; } = new List<TruckViewModel>();
        public List<ContainerViewModel> Containers { get; set; } = new List<ContainerViewModel>(); 
        
          public List<TruckViewModel> TruckSelections { get; set; } = new List<TruckViewModel>();
        public List<TruckViewModel> AvailableTrucks { get; set; } // Paginated/filtered
        
        public int TotalTrucks { get; set; }  // <-- HERE
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
    }
    
    public class ContainerViewModel
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Size { get; set; }
    }
}