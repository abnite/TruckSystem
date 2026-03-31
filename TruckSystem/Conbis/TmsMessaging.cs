using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsMessaging
    {
        public int MessageId { get; set; }
        public int SessionContainerId { get; set; }
        public int MessageType { get; set; }
        public int Delivered { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string MessageReference { get; set; }
    }
}
