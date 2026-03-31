using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.Models
{
	public class PublicHoliday
	{
		[Key]
		public int publicHolidayId { get; set; }
		[Required]
		public string PublicHolidayName { get; set; }
        [Required]
        public DateTime PublicHolidayDate { get; set; }

        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string DeleteReason { get; set; }

        public PublicHoliday()
		{
			DateCreated = DateTime.UtcNow;
		}
	}
}

