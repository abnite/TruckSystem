using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;


namespace TruckSystem.Models
{
    public class Unit
    {
        [Key]
        public int UnitID { get; set; }
        [Required]
        public string UnitName { get; set; }
        public int UnitFreeDays { get; set; }
        public DateTime DateCreated { get; set; }
        public string Token { get; set; }
        public Boolean IsDeleted { get; set; }
        public ApplicationUser DeletedBy { get; set; }
        public DateTime? DateDeleted { get; set; }
        public ApplicationUser CreatedBy { get; set; }
        public string EntryType { get; set; }
        public ICollection<Truck> Trucks { get; set; }
        public ICollection<ContainerDetail> ContainerDetails { get; set; }
        public ICollection<ApplicationUser> ApplicationUsers { get; set; }
              
       public Unit()
        {
            DateCreated = DateTime.UtcNow;

        }
    }
}
