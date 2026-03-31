using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels
{
    public class TmsContainerConditionSubmissionViewModel
    {
        public Guid TruckId { get; set; }
        public List<TmsContainerConditionViewModel> ContainerData { get; set; } = new List<TmsContainerConditionViewModel>();
    }
}