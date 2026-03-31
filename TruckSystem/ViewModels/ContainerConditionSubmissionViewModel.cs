using System.Collections.Generic;

namespace TruckSystem.ViewModels
{
    public class ContainerConditionSubmissionViewModel
    {
        public int TruckId { get; set; }
        public List<ContainerConditionViewModel> ContainerData { get; set; }
    }
}