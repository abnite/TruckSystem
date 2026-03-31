using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsExportLoadContainers
    {
        public uint ExportContainerId { get; set; }
        public int ReleaseOrderId { get; set; }
        public uint SessionContainerId { get; set; }
        public int? DepotStockId { get; set; }
        public DateTime LastUpdate { get; set; }
        public string Consignee { get; set; }
        public int? ExportAgentId { get; set; }
        public string GoodsDescription { get; set; }
        public int? VesselId { get; set; }
    }
}
