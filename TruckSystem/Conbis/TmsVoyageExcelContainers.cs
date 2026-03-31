using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsVoyageExcelContainers
    {
        public uint ContainerId { get; set; }
        public uint? ImportId { get; set; }
        public string ItemSerial { get; set; }
        public string Position { get; set; }
        public string ContainerNumber { get; set; }
        public string IsoCode { get; set; }
        public string Soc { get; set; }
        public string FullStatus { get; set; }
        public string PortOfLoading { get; set; }
        public string PortOfDischarge { get; set; }
        public string GrossWeight { get; set; }
        public string TareWeight { get; set; }
        public string NetWeight { get; set; }
        public string ContainerOperator { get; set; }
        public string BlNumber { get; set; }
        public string Icd { get; set; }
        public string Imco { get; set; }
        public string FinalPortOfDischarge { get; set; }
        public string TradeType { get; set; }
        public string CountryOfOrigin { get; set; }
        public string UnNumber { get; set; }
        public string HsCode { get; set; }
        public string ContentOfGoods { get; set; }
        public string ImporterAddress { get; set; }
        public string Oog { get; set; }
        public string TempRequired { get; set; }
        public string TempUnit { get; set; }
        public string Ventilation { get; set; }
        public string Humidity { get; set; }
        public string SealNumber { get; set; }
    }
}
