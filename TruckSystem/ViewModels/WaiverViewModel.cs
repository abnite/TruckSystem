namespace TruckSystem.ViewModels
{
    public class WaiverViewModel
    {
       /* [Required]
        public int TruckEntryId { get; set; }
        public int WaitingID { get; set; }
        public int UnitID { get; set; }
        [Required]
        [RegularExpression("([1-9]*)", ErrorMessage = "Number must be a Greater than 0")]
        public int WaivedDays { get; set; }
        public string Token { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public string Reason { get; set; }*/
       
       
       public string TruckNo { get; set; }
       public int DaysSpent { get; set; }
       public int PayableDays { get; set; }
       public int TruckEntryId { get; set; }
       public int WaitingID { get; set; }
       public int WaivedDays { get; set; }
       public string Reason { get; set; }

    }
}