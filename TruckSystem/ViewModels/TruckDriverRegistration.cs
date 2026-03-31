using System;

namespace TruckSystem.ViewModels
{
    public class TruckDriverRegistration
    {
        // Properties from TruckRegister
        public int TruckID { get; set; }
        public string TruckNo { get; set; }
        public string TruckCountryName { get; set; }
        public int AxleType { get; set; }
        public string Colour { get; set; }
        public bool IsAvailable { get; set; }
        public string TruckLocation { get; set; }
        public DateTime TruckDateCreated { get; set; }
        public string TruckCreatedBy { get; set; }

        // Properties from Driver
        public int DriverID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string LicenseNo { get; set; }
        public DateTime? LicenseExpireDate { get; set; }
        public string DriverCountryName { get; set; }
        public DateTime DriverDateCreated { get; set; }
        public string DriverCreatedBy { get; set; }
    }
}