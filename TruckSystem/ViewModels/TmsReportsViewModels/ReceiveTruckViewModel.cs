using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.TmsReportsViewModels
{
    public class ReceiveTruckViewModel
    {
        public string SearchInterchangeNo { get; set; }

        public string TruckNo { get; set; }
        public string InterchangeNo { get; set; }
        public string DriverName { get; set; }
        public DateTime? ExitDate { get; set; }
        public Guid TruckEntryId { get; set; }

        public List<AssignedContainerViewModel> AssignedContainers { get; set; }
        public List<ReceiveContainerConditionViewModel> ContainerCondition { get; set; }
        public string ErrorMessage { get; set; }
    }
    
    public class AssignedContainerViewModel
    {
        public string ContainerNo { get; set; }
        public int Size { get; set; }
        public string LoadingStatus { get; set; }
        public DateTime DateLoaded { get; set; }
        public string AddedBy { get; set; }
    }
    
    
    public class ReceiveContainerConditionViewModel
    {
        public string ContainerNo { get; set; }
        public string Condition { get; set; }
        public string DamagePart { get; set; }
        public string Description { get; set; }
        public DateTime DateAdded { get; set; }
        public string AddedBy { get; set; }
    }
}