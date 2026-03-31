using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.CommonEntity;
using TruckSystem.Data;

namespace TruckSystem.Models
{
    public class TransferNote
    {
        [Key]
        public int TransferNoteId { get; set; } 
        [Required]
        public string TransferNoteNo { get; set; }
        [Required]
        public int? TruckEntryId { get; set; }
        public TruckEntry TruckEntry { get; set; }
        [Required]
        public DateTime? FinalDate { get; set; }
       // [Required]
        public string BLNo { get; set; }
       // [Required]
        public string DONo { get; set; }
        [Required]
        public string DriverNo { get; set; }
        [Required]
        public string Destination { get; set; }
      //  [Required]
        public string GoodDescription { get; set; }
        [Required]
        public string TruckBackNo { get; set; }
        //[Required]
        public string Agency { get; set; }
        [Required]
        public string AgentName { get; set; }
        [Required]
        public string AgentPhoneNo{ get; set; }
        [Required]
        public string AgentId { get; set; }
        public ApplicationUser AddedBy { get; set; }
        public DateTime? DateAdded { get; set; }
        public Boolean? IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public string DeleteReason { get; set; }
        
        public bool arrivalStatus { get; set; }
        public string SealNumber { get; set; }
        public string ShippingLineReferenceNo { get; set; }


        public TransferNote()
        {
            DateAdded=DateTime.UtcNow;
            IsDeleted = false;
        }
        
    }
}