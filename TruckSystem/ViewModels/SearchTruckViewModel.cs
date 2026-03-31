using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TruckSystem.ViewModels
{
    public class SearchTruckViewModel
    {
       [Required]
        public string TruckNo { get; set; }
        public int TruckID { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
