using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TFrtcnt
    {
        public int Containerid { get; set; }
        public string Jobno { get; set; }
        public string Containerno { get; set; }
        public string DlvOrderNo { get; set; }
        public string Isocode { get; set; }
        public string Rotation { get; set; }
        public string Blnumber { get; set; }
        public string Filename { get; set; }
        public string Dlvstatus { get; set; }
        public string ImdgCode { get; set; }
        public string TradeType { get; set; }
        public string ShipmentType { get; set; }
        public sbyte? FullStatus { get; set; }
        public sbyte? OogStatus { get; set; }
        public DateTime? DischargeDate { get; set; }
    }
}
