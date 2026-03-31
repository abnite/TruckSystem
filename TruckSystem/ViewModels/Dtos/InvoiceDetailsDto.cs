using System;
using System.Collections.Generic;

namespace TruckSystem.ViewModels.Dtos
{
    public class InvoiceDetailsDto
    {
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public uint PaymentStatus { get; set; }
        public string DeliveryOrderNumber { get; set; }
        public string BLNo { get; set; }
        public string DeliveryTerminal { set; get; }
        public decimal? Amount { get; set; }
        public string ScheduleDate { get; set; }
        
        public List<ContainerDto> Containers { get; set; } = new List<ContainerDto>();
    }
}