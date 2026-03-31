using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsTruckDailyAssignment : EntityHelper
    {
        [Required(ErrorMessage = "Select Truck")]
        [ForeignKey("TmsTruckRegisterId")]
        public Guid TmsTruckRegisterId { get; set; }  // Explicit foreign key property
        public TmsTruckRegister TmsTruckRegister { get; set; }

        [Required(ErrorMessage = "Select Terminal (Location)")]
        [ForeignKey("UnitId")]
        public int UnitId { get; set; }
        public Unit Unit { get; set; }

        [Required(ErrorMessage = "Assignment Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AssignmentDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Expiry Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddDays(1).AddSeconds(-1); // End of day

        [Required]
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Active;
        

        // Additional useful fields
        public string AssignmentNotes { get; set; } // Any special instructions
        public bool IsReassigned { get; set; } = false; // If this is a reassignment
    }

    public enum AssignmentStatus
    {
        Active,
        Expired,
        Cancelled,
        Completed
    }
}