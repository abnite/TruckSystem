using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TMmvslDuplicate
    {
        public int DataId { get; set; }
        public string CommonRefNum { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string MessageType { get; set; }
        public string SenderId { get; set; }
        public string ReceipientId { get; set; }
        public string RotationNo { get; set; }
        public string RotationDate { get; set; }
        public string VesselName { get; set; }
        public string VoyageNo { get; set; }
        public string CarrierCode { get; set; }
        public string InOutBoud { get; set; }
        public string Pod { get; set; }
        public string Pol { get; set; }
        public string NextPort { get; set; }
        public string FinalPort { get; set; }
        public string AgentName { get; set; }
        public string CustOffCode { get; set; }
        public string Eta { get; set; }
        public string Etd { get; set; }
        public string BerthRequest { get; set; }
        public string Ata { get; set; }
        public string Cdd { get; set; }
        public string IssuedDate { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public int? ReadStatus { get; set; }
        public DateTime? ReadDate { get; set; }
    }
}
