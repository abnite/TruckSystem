using System.Collections.Generic;

namespace TruckSystem.ViewModels.TruckAppointment
{
    public class TruckViewModel
    {
        public string Id { get; set; }
        public string LicensePlate { get; set; }
        public string DriverName { get; set; }
        public string DriverContact { get; set; }
        public List<string> ContainerNumbers { get; set; } = new List<string>();
    }
}