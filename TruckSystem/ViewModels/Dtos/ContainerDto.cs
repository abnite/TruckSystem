using System;

namespace TruckSystem.ViewModels.Dtos
{
    public class ContainerDto
    {
        public string ContainerNumber { get; set; }
        public string Size { get; set; }
        public int IsScheduled { get; set; }
        public DateTime? ScheduledDate { get; set; }
    }
}