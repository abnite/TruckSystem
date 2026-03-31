using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    public class UpdateOutStandingTruckController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> SignInManager;
        public readonly RoleManager<ApplicationRoles> RoleManager;
        public readonly TruckDbContext Db;
        private readonly DataHelper myHelper;
        public UpdateOutStandingTruckController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignInManager,
            RoleManager<ApplicationRoles> RoleManager, TruckDbContext Db,DataHelper myHelper)
        {
            this.SignInManager = SignInManager;
            this.RoleManager = RoleManager;
            this.userManager = userManager;
            this.Db = Db;
            this.myHelper = myHelper;

        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }

        //Update outStanding Trucks Using Dte
        public async Task<IActionResult> UpdateUsingDate(UpdateOutstandingTruckViewModel model)
        {
            if (model.StartDate != null)
            {
                var getTruckEntryDate =
                    await Db.TruckEntries.Where(i => i.DateArrival <= model.StartDate && i.status==false).ToListAsync();
                if (getTruckEntryDate.Count > 0)
                {
                    foreach (var a in getTruckEntryDate)
                    {
                        var getTruckEntry = await Db.TruckEntries.Where(i => i.TruckEntryId == a.TruckEntryId).Include(i=>i.Unit)
                            .FirstOrDefaultAsync();

                   
                       // var getExitDetails = await Db.ExitTrucks.Where(i =>
                        //    i.status == false && i.TruckEntryId == a.TruckEntryId).FirstOrDefaultAsync();
                        var getTruckRegisted =await Db.TruckRegisters.Where(i => i.TruckID == getTruckEntry.TruckID)
                            .FirstOrDefaultAsync();
                    
                        var getUserID = myHelper.GetLoggedInuser();
                 
                        getTruckRegisted.IsAvailable = true;
                        if (getTruckEntry.Unit.UnitName.Contains("Devanning"))
                        {
                            getTruckEntry.Arrive = "Yes";
                        }

                        //db.ExitTrucks.Add(model);
                        getTruckEntry.status = true;
                       
                            ExitTruck ExitTruck = new ExitTruck
                            {
                                TruckEntryId = getTruckEntry.TruckEntryId,
                                DateExit = getTruckEntry.DateArrival.AddDays(1),
                                status = true,
                                CreatedBy = getUserID,
                            };

                            Db.ExitTrucks.Add(ExitTruck);
                        
                        await Db.SaveChangesAsync();
                        TempData["Message"] = "Truck Exited successfully";

                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "No record Found";
                }
               

            }
            return View("index");
        }

        public async Task<IActionResult> ClearUnArriveTruck(UpdateOutstandingTruckViewModel model)
        {
            if (model.StartDate != null)
            {
                var getTruckEntryDate =
                    await Db.TruckEntries.Where(i => i.DateArrival <= model.StartDate && i.status==true && i.Arrive=="").ToListAsync();
                var getTrucks = await Db.ExitTrucks
                    .Where(i => i.TruckEntry.Arrive != "Yes" && i.DateExit<=model.StartDate && i.TruckEntry.Unit.EntryType == "First Entry" &&
                                i.TruckEntry.status == true && i.ReleaseInstruction == "Stuffed")
                    .Include(i => i.TruckEntry).ToListAsync();

                foreach (var a in getTrucks)
                {
                    var getTruckEntry = await Db.TruckEntries.Where(i => i.TruckEntryId == a.TruckEntryId).Include(i=>i.Unit)
                        .FirstOrDefaultAsync();
                    getTruckEntry.Arrive = "Yes";
                    await Db.SaveChangesAsync();
                }
                TempData["Message"] = "Truck Exited successfully" +getTrucks.Count;

            }
            else
            {
                TempData["ErrorMessage"] = "Select Date";
            }
            return View("Index");
        }
    }
}

