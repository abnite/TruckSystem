using System;
using System.Collections.Generic;

namespace TruckSystem.Conbis
{
    public partial class TmsImages
    {
        public int Dataid { get; set; }
        public int ObjectId { get; set; }
        public string ObjectType { get; set; }
        public string ImageType { get; set; }
        public byte[] Image { get; set; }
        public string Remarks { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}
