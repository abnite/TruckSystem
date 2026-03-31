using System;

namespace TruckSystem.ApplicationClass
{
    public class TruckSystemAutoConfirmSettings
    {
        public bool EnableAutoConfirmOldTruckArrivals { get; set; }
        public DateTime CutoffDate { get; set; }
    }
}