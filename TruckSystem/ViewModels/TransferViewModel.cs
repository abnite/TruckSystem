using System;
namespace TruckSystem.ViewModels
{
    public class TransferViewModel
    {
        public int ContinerID { get; set; }
        public string ContainerNo { get; set; }
        public int ContainerSize { get; set; }
        public int TruckEntryId { get; set; }
        public int TransferTOEntryID { get; set; }
        public DateTime DateTransfered { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }

        public TransferViewModel()
        {
        }
    }
}
