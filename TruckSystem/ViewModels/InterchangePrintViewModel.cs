using System.Collections.Generic;
using TruckSystem.Models;

namespace TruckSystem.ViewModels
{
    public class InterchangePrintViewModel
    {
        public Interchange Interchange { get; set; }
        public List<TmsContainerAssignment> Containers { get; set; }
        public List<TmsContainerCondition> ContainerConditions { get; set; }
        public TmsExitTruck ExitDetails { get; set; }
    }
}