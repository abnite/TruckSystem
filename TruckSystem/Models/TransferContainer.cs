using System;
using System.ComponentModel.DataAnnotations;

namespace TruckSystem.Models
{
    public class TransferContainer
    {
        [Key]
        public int TransferContainerId { get; set; }
        public int TransferId { get; set; }
        public Transfer Transfer { get; set; }
        public int ContainerID { get; set; }
        public string ContainerStatus { get; set; }
        public DateTime DateCreated { get; set; }
        public TransferContainer()
        {
            DateCreated = DateTime.UtcNow;
        }
    }
}
