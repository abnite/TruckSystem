using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TruckSystem.ViewModels.TruckAppointment.Admin
{
    public class SlotIndexViewModel
    {
        public DateTime SelectedDate { get; set; }
        public string SelectedTerminal { get; set; }
        public List<SlotViewModel> Slots { get; set; }
        public List<SelectListItem> Terminals { get; set; }
        public List<DateTime> DateRange { get; set; }
    }
}