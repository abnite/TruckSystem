using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsTruckEntry : EntityHelper
    {
        [Required(ErrorMessage = "Select Truck")]
        [ForeignKey("TmsTruckRegisterId")]
        public Guid TmsTruckRegisterId { get; set; }
        public TmsTruckRegister TmsTruckRegister { get; set; }

        [ForeignKey("TmsDriverRegistrationId")]
        public Guid? TmsDriverRegistrationId { get; set; }
        public TmsDriverRegistration TmsDriverRegistration { get; set; }
        
        [Required(ErrorMessage = "Select Terminal")]
        [ForeignKey("UnitId")]
        public int UnitId { get; set; }
        public Unit Unit { get; set; }
   
        [Required(ErrorMessage = "Select Truck Arrival Date")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime DateArrival { get; set; } = DateTime.Now;
   
        public EntryStatus Status { get; set; } = EntryStatus.In_Terminal;
   
        [Display(Name = "Interchange No")]
        [StringLength(50)]
        public string InterchangeNo { get; set; }

        
        public bool Arrival { get; set; }

        // Navigation property for activities
        public ICollection<TmsActivity> Activities { get; set; }
    }

    public enum EntryStatus
    {
        In_Terminal,
        Processing,
        Completed,
        Cancelled
    }
}