using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckSystem.Data;
using TruckSystem.Models;

namespace TruckSystem.ApplicationClass
{
    public class seed
    {
        private TruckDbContext db;
        private readonly RoleManager<ApplicationRoles> roleManager;
        private readonly UserManager<ApplicationUser> userManager;

        public seed(TruckDbContext db, RoleManager<ApplicationRoles> roleManager, UserManager<ApplicationUser> userManager)
        {
            this.db = db;
            this.roleManager = roleManager;
            this.userManager = userManager;

        }

        public async void insertDB()
        {
            string[] Roles = new string[] { "Admin", "Operation", "Audit","Security","Logistics", "OperationT1", "OperationT2", "OperationGJT", "OperationMPS/T3"};
            

            foreach (var Role in Roles)
            {
                var roleStore = new RoleStore<IdentityRole>(db);
                if (!db.Roles.Any(r => r.Name == Role))
                {
                    ApplicationRoles applicationRole = new ApplicationRoles();
                    applicationRole.Name = Role;
                    applicationRole.NormalizedName = Role.ToUpper();

                    IdentityResult identityResult = await roleStore.CreateAsync(applicationRole);
                }
            }
            if (!db.Users.Any(u => u.UserName == "admin"))
            {
                ApplicationUser NewUser = new ApplicationUser
                {
                    UserName = "admin",
                    LastName = "Administrator",
                    FirstName = "Super",

                };
                IdentityResult results = userManager.CreateAsync(NewUser, "password@1").Result;
                IdentityResult addRole = userManager.AddToRoleAsync(NewUser, "Admin").Result;
            }

            if (!db.Country.Any(u => u.CountryName == "Ghana"))
            {
                //DateTime mydate= Convert.ToDateTime()
                var getUser =userManager.FindByNameAsync("Admin").Result;
                Country country = new Country
                {
                    CountryName = "Ghana",
                    DateCreated = DateTime.UtcNow,
                    CreatedBy = getUser,
                };

                db.Country.Add(country);
                db.SaveChanges();
            }

            if (!db.Drivers.Any(u=>u.FirstName=="N/A"))
            {
                 //DateTime mydate= Convert.ToDateTime()

                Driver newDriver = new Driver
                {
                    FirstName = "N/A",
                    LastName = "N/A",
                    LicenseNo = "000000",
                    LicenseExpireDate = Convert.ToDateTime("3020-01-21"),
                    CountryID=1,
                };

                db.Drivers.Add(newDriver);
                db.SaveChanges();
            }
            if(db.ByPassDays.Count()<1)
            {
                ByPassDays byPass = new ByPassDays
                {
                    ByPass = false
                };
                db.ByPassDays.Add(byPass);
                db.SaveChanges();
            }


        }
    }
}
