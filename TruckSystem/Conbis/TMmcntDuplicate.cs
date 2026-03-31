using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TMmcntDuplicate
    {
        public int DataId { get; set; }
        public string CommonRefNum { get; set; }
        public string MasterBlnumber { get; set; }
        public string Blnumber { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string ContainerNo { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public string SealNumber { get; set; }
        public string BlgrossWeight { get; set; }
        public string GrossWeight { get; set; }
        public string IsoCode { get; set; }
        public string Imdgcode { get; set; }
        public string ConsigneeAddress { get; set; }
        public string TradeType { get; set; }
        public string Festatus { get; set; }
        public string TareWeight { get; set; }
        public string Volume { get; set; }
        public string GoodDescription { get; set; }
        public string ShipmentType { get; set; }
        public string NoOfVehicles { get; set; }
    }
}
