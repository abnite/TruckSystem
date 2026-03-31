using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TruckSystem.CommonEntity;

namespace TruckSystem.Models
{
    public class TmsActivity : EntityHelper
    {
        [Required(ErrorMessage = "Truck Entry must be selected")]
        [ForeignKey("TmsTruckEntryId")]
        public Guid TmsTruckEntryId { get; set; }
        public TmsTruckEntry TmsTruckEntry { get; set; }

        [Required(ErrorMessage = "Activity Type is required")]
        public ActivityType ActivityType { get; set; }

        [Display(Name = "Container Number")]
        [StringLength(50)]
        public string ContainerNumber { get; set; }

        [Required(ErrorMessage = "Location must be selected")]
        [ForeignKey("UnitId")]
        public int UnitId { get; set; }
        public Unit Unit { get; set; }

        [Required(ErrorMessage = "Activity Date and Time is required")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime ActivityDateTime { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string Notes { get; set; }

        public ActivityStatus Status { get; set; } = ActivityStatus.InProgress;
    }

    public enum ActivityType
    {
        GateIn,
        ContainerLoading,
        ExitTerminalGate,
        TerminalGateIn,
        ContainerScan,
        WaitingCustomEscort,
        ExitPortGate,
        DestinationEntry,
        DestinationExit
    }

    public enum ActivityStatus
    {
        InProgress,
        Completed,
        Cancelled,
        OnHold
    }
}