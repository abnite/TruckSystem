namespace TruckSystem.ViewModels
{
    public class TruckDriverRegistrationViewModel
    {
        public PaginatedList<TruckDriverRegistration> TruckRegistrations { get; set; }
        public PaginatedList<TruckDriverRegistration> DriverRegistrations { get; set; }
        public string TruckSearch { get; set; }
        public string DriverSearch { get; set; }
        public int TruckPageIndex { get; set; }
        public int DriverPageIndex { get; set; }
        public int TruckTotalCount { get; set; }
        public int DriverTotalCount { get; set; }
    }
}