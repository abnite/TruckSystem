using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TRecipientsEmail
    {
        public int EmailId { get; set; }
        public int? RecipientId { get; set; }
        public string Email { get; set; }
        public int? EmailStatus { get; set; }
        public int? Deleted { get; set; }
    }
}
