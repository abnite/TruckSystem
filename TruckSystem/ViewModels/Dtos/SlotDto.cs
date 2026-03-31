using System;

namespace TruckSystem.ViewModels.Dtos
{
    public class SlotDto
    {
        public Guid Id { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int MaxCapacity { get; set; }
        public int AvailableCapacity { get; set; }
    }
}