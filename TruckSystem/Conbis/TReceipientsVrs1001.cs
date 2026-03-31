using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TReceipientsVrs1001
    {
        public int ReceipientId { get; set; }
        public int? LineId { get; set; }
        public int? AgentId { get; set; }
        public string Sender { get; set; }
        public string Receipient { get; set; }
        public string ReceipientName { get; set; }
        public sbyte? ReceipientStatus { get; set; }
        public string MsgSendingCode { get; set; }
        public string MsgReceptionCode { get; set; }
        public string MsgVersion { get; set; }
        public string TransmissionMode { get; set; }
        public string MsgRef { get; set; }
        public string FtpServer { get; set; }
        public string FtpUsername { get; set; }
        public string FtpPassword { get; set; }
        public string FtpPort { get; set; }
        public string FtpUploadFolder { get; set; }
        public string FtpDownloadFolder { get; set; }
        public DateTime Entrydate { get; set; }
        public DateTime? Lastupdate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
