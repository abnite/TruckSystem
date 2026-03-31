using System;
using System.ComponentModel.DataAnnotations;
using TruckSystem.Data;

namespace TruckSystem.Models
{
	public class ByPassDays
	{
        [Key]
        public int ByPassDaysID { get; set; }  
  
        public Boolean ByPass { get; set; }

        public ByPassDays()
		{
		}
	}
}

