using System;

namespace TruckSystem.ViewModels
{
    public class PrepareInterchangeViewModel
    {
        public Guid TruckId { get; set; }
        public string DONumbers { get; set; } // as CSV string
        public string BLNumbers { get; set; }
        public string AgencyNames { get; set; }
        public string GoodsDescriptions { get; set; }
        public string VesselNames { get; set; }
        public string ShippingLines { get; set; }
        
    }
}