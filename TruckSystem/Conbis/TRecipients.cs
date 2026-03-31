using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TRecipients
    {
        public int RecipientId { get; set; }
        public string RecipientName { get; set; }
        public string RecipientCode { get; set; }
        public sbyte? RecipientStatus { get; set; }
        public string RecipientInterchangeId { get; set; }
        public string MessageVersion { get; set; }
        public string TransmissionMode { get; set; }
        public int? GphaFtp { get; set; }
        public string InterchangeControlRef { get; set; }
        public string FtpServer { get; set; }
        public string FtpUsername { get; set; }
        public string FtpPassword { get; set; }
        public string FtpPort { get; set; }
        public string FtpUploadFolder { get; set; }
        public string FtpDownloadFolder { get; set; }
        public string FtpSharedFolder { get; set; }
        public string FtpUploadFolderGpha { get; set; }
        public string FtpDownloadFolderGpha { get; set; }
        public DateTime? StartProcessingTime { get; set; }
        public DateTime? LastProcessingTime { get; set; }
        public DateTime? NextProcessingTime { get; set; }
        public int? Interval { get; set; }
        public DateTime? Entrydate { get; set; }
        public DateTime? Lastupdate { get; set; }
        public sbyte? Deleted { get; set; }
    }
}
