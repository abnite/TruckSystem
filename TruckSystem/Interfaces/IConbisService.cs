using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TruckSystem.Interfaces
{
    public interface IConbisService
    {
        Task<InvoiceDetails> GetInvoiceDetailsAsync(string invoiceNumber);
    }
    
    public class InvoiceDetails
    {
        public uint InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public uint PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string DeliveryOrderNumber { get; set; }
        public string BLNo { get; set; }
        public string DeliveryTerminal { set; get; }
        public string ScheduleDate { get; set; }
        
        public List<ContainerInfo> Containers { get; set; } = new List<ContainerInfo>();
    }

    public class ContainerInfo
    {
        public string ContainerNumber { get; set; }
        public string Size { get; set; }
        public string Type { get; set; }
        public int IsScheduled { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string TerminalLocation { get; set; }
    }
}
