using System.Collections.Generic;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class WaiverIndexViewModel
    {
        public string TruckNo { get; set; }
        public List<TruckDropdownItem> AllWaitingTrucks { get; set; } = new List<TruckDropdownItem>();
        public List<WaitingArea> WaitingAreaDetails { get; set; } = new List<WaitingArea>();
        public List<Waiver> WaiverDetails { get; set; } = new List<Waiver>();
    }

    public class TruckDropdownItem
    {
        public string TruckNo { get; set; }
    }

    public class AddWaiverViewModel
    {
        public int WaitingID { get; set; }
        public int TruckEntryId { get; set; }
        public string TruckNo { get; set; }
        public int DaysSpent { get; set; }
        public int PayableNights { get; set; }
        public int MaxWaivableDays { get; set; }
        public int WaivedDays { get; set; }
        public string Reason { get; set; }
    }

    public class ExitWaiverTruckViewModel
    {
        public string TruckNo { get; set; }
    }
}