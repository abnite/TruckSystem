using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels
{
    public class TmsContainerSerialNoSubmissionViewModel
    {
        public Guid TruckId { get; set; }
        public List<TmsContainerSerialNoViewModel> ContainerData { get; set; } = new List<TmsContainerSerialNoViewModel>();
    }
}