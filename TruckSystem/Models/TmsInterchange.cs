using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TmsInterchange:EntityHelper
    {
        [Required]
        public string InterchangeNo { get; set; }
        [Required]
        public Guid TmsTruckEntryId { get; set; }
        public TmsTruckEntry TmsTruckEntry { get; set; }
        [Required]
        public DateTime? FinalDate { get; set; }
       // [Required]
        public string BLNo { get; set; }
       // [Required]
        public string DONo { get; set; }
       // [Required]
        public string DriverNo { get; set; }
        [Required]
        public string Destination { get; set; }
      //  [Required]
        public string GoodDescription { get; set; }
        public string VesselName { get; set; }
        public string ShippingLine { get; set; }
        [Required]
        public string TruckBackNo { get; set; }
        //[Required]
        public string Agency { get; set; }
        //[Required]
        public string AgentName { get; set; }
       // [Required]
        public string AgentPhoneNo{ get; set; }
      //  [Required]
        public string AgentId { get; set; }
        
        public string SealNumber { get; set; }
        public string ShippingLineReferenceNo { get; set; }
        
        public string TransferType { get; set; }
        
        public bool IsReceived { get; set; } = false;

        public DateTime? ReceivedDate { get; set; }

        public string ReceivedByUserId { get; set; } 
        public ApplicationUser ReceivedByUser { get; set; }


        public TmsInterchange()
        {
            DateAdded=DateTime.UtcNow;
            IsDeleted = false;
        }
        
    }
}