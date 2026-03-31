using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TPiMessages
    {
        public int DataId { get; set; }
        public string Id { get; set; }
        public string PhoneNumber { get; set; }
        public string ClientCode { get; set; }
        public string SimNo { get; set; }
        public string Imei { get; set; }
        public string Topic { get; set; }
        public string SearchType { get; set; }
        public string SearchValue { get; set; }
        public string Examination { get; set; }
        public string ExamValue { get; set; }
        public DateTime? RecordDate { get; set; }
        public string Message { get; set; }
        public DateTime? EntryDate { get; set; }
        public sbyte Replied { get; set; }
        public DateTime? ReplyDate { get; set; }
        public sbyte Deleted { get; set; }
    }
}
