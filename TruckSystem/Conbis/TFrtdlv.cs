using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TFrtdlv
    {
        public string Jobno { get; set; }
        public string DlvOrderNo { get; set; }
        public DateTime? DlvOrderDate { get; set; }
        public string DlvGdsLocCode { get; set; }
        public string DlvTyp { get; set; }
        public int? DlvContRelno { get; set; }
        public string DlvRmk1 { get; set; }
        public string DlvRmk2 { get; set; }
        public string DlvRmk3 { get; set; }
        public string DlvRmk4 { get; set; }
        public string DlvRmk5 { get; set; }
        public string DlvCompStatus { get; set; }
        public string DlvApprStatus { get; set; }
        public DateTime? DlvProdDate { get; set; }
        public DateTime? DlvSentDate { get; set; }
        public string DlvReadStatus { get; set; }
        public DateTime? DlvRecvDate { get; set; }
        public string Intctrlref { get; set; }
        public string Msgrefno { get; set; }
        public string DlvUserId { get; set; }
        public DateTime? DlvShpDate { get; set; }
        public DateTime? DlvExpDate { get; set; }
        public string Rotation { get; set; }
        public string Blnumber { get; set; }
        public string Dostatus { get; set; }
        public string Isactive { get; set; }
        public string Carriercode { get; set; }
        public string Docode { get; set; }
        public string Filename { get; set; }
        public string RcvnPty { get; set; }
        public string NotifyPty { get; set; }
        public int DelVersion { get; set; }
        public int RotVersion { get; set; }
        public int BlnoVersion { get; set; }
        public string Voyage { get; set; }
        public string Vsl { get; set; }
        public string Pod { get; set; }
        public int ManifestedQty { get; set; }
        public decimal ManifestedWt { get; set; }
        public DateTime? RotationDate { get; set; }
        public string Bltype { get; set; }
        public string GoodsDesc { get; set; }
        public string Boeno { get; set; }
        public string Cneecode { get; set; }
        public string Cneename { get; set; }
        public string Cneeadd { get; set; }
        public string ImpCode { get; set; }
        public string ImpName { get; set; }
        public string ImpAddress { get; set; }
        public string DecCode { get; set; }
        public string DecName { get; set; }
        public string DecAddress { get; set; }
        public string Marks { get; set; }
        public string ExamUpd { get; set; }
        public string ExamStatus { get; set; }
        public string Regime { get; set; }
        public string Boever { get; set; }
        public DateTime? Decdt { get; set; }
        public DateTime? Prodt { get; set; }
        public string DlvReleaseType { get; set; }
        public string Boestatus { get; set; }
    }
}
