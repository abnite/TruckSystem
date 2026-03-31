using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class EdiMessagingResponse
    {
        public int DataId { get; set; }
        public string ResponseSender { get; set; }
        public string ResponseRefNumber { get; set; }
        public string ResponseRefQualifier { get; set; }
        public string ResponseCode { get; set; }
        public string ResponseDate { get; set; }
        public sbyte? ResponseStatus { get; set; }
        public int? MessageType { get; set; }
        public DateTime? InsertDate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
