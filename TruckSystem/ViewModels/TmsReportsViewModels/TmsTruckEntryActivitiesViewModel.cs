using System;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class TmsTruckEntryActivitiesViewModel
    {
        public string TruckNumber { get; set; }
        public Guid EntryId { get; set; }
        public string Status { get; set; }
        public ApplicationClass.PaginatedList<TmsActivity> Activities { get; set; }
    }
}