using System;
using TruckSystem.Models;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class GlobalTransitViewModel
    {
        public TmsExitTruck ExitRecord { get; set; }
        public string TruckNo { get; set; }
        public string DriverName { get; set; }
        public string DepartureTerminal { get; set; }
        public DateTime DepartureTime { get; set; }
        public string InterchangeNo { get; set; }
        public string DestinationTerminal { get; set; }
        public TimeSpan TransitTime { get; set; }
        public TerminalTransitConfig TransitConfig { get; set; }

        // Expected Time Calculation
        private TimeSpan ExpectedTime 
        {
            get 
            {
                if (TransitConfig == null) return TimeSpan.Zero;
                return TimeSpan.FromHours(TransitConfig.ExpectedHours) +
                       TimeSpan.FromMinutes(TransitConfig.BufferMinutes);
            }
        }

        // Status Property
        public string Status
        {
            get
            {
                if (TransitConfig == null)
                    return "Unconfigured";

                return TransitTime > ExpectedTime ? "Delayed" : "On Time";
            }
        }

        // StatusClass Property using Switch Statement
        public string StatusClass
        {
            get
            {
                switch (Status)
                {
                    case "Delayed":
                        return "danger";
                    case "On Time":
                        return "success";
                    default:
                        return "warning";
                }
            }
        }

        // Expected Duration Display
        public string ExpectedDuration
        {
            get
            {
                if (TransitConfig == null)
                    return "N/A";

                return $"{TransitConfig.ExpectedHours}h {TransitConfig.BufferMinutes}m";
            }
        }

        // Time Difference Calculation
        public string TimeDifference
        {
            get
            {
                if (TransitConfig == null) return "N/A";

                var difference = TransitTime - ExpectedTime;
                var sign = difference.TotalMinutes >= 0 ? "+" : "-";
                var absoluteDifference = difference.Duration(); // Makes the difference always positive

                // Calculate days, hours, and minutes
                var days = Math.Floor(absoluteDifference.TotalDays);
                var hours = absoluteDifference.Hours;
                var minutes = absoluteDifference.Minutes;

                // Display with correct format
                if (days > 0)
                    return $"{sign}{days}d {hours}h {minutes}m";
                else
                    return $"{sign}{hours}h {minutes}m";
            }
        }

    }
}
