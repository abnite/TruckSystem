using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.Models
{
    public class AuditTrail
    {
        [Key]
        public int TrailId { get; set; }
        public string TrailActivity { get; set; }
        public string ChangedBy { get; set; }
        public string KeyValues { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public DateTime ChangedDate { get; set; }
        public string TableName { get; set; }
        public string Ipaddress { get; set; }
        public string MacAddreess { get; set; }

    }
}
