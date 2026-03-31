using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TruckSystem.ViewModels.TruckAppointment.Admin
{
    public class SlotEditViewModel
    {
        
        public Guid Id { get; set; }
        public DateTime SlotDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Terminal { get; set; }
        public int MaxTrucks { get; set; }
        public bool IsActive { get; set; }
        public List<SelectListItem> Terminals { get; set; }
    }
}