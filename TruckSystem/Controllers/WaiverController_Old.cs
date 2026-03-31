using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize(Policy = "AddWaiverPolicy")]

    public class WaiverController_Old : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public WaiverController_Old(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }

        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> IndexOld()
        {
            int userUnitId = myHelper.getUserLocation();

            var model = new WaiverPageViewModel
            {
                TruckNo = null, // No truck selected on first load
                TrucksAtWaitingArea = await db.WaitingAreas
                    .Include(w => w.TruckEntry)
                    .ThenInclude(t => t.TruckRegister)
                    .Where(w => w.ExitDate == null && w.TruckEntry.UnitID == userUnitId && !w.TruckEntry.status)
                    .ToListAsync(),

                WaiverDetails = await db.Waivers
                    .Include(w => w.TruckEntry).ThenInclude(t => t.TruckRegister)
                    .Include(w => w.CreatedBy)
                    .Include(w => w.Unit)
                    .Include(w => w.WaitingArea)
                    .Where(w => !w.IsDeleted && w.UnitID == userUnitId)
                    .OrderByDescending(w => w.DateCreated)
                    .ToListAsync(),

                Holidays = await db.publicHolidays
                    .Where(h => !h.IsDeleted)
                    .Select(h => h.PublicHolidayDate)
                    .ToListAsync(),

                UnitFreeDays = 0, // No truck selected yet
            };

            return View(model);
        }

        
        public IActionResult SearchContainer(ExitTruckViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var GetTruckCount = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false)
                .Count();
            if (GetTruckCount > 0)
            {
                var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false)
                    .FirstOrDefault();

                var CountCon = db.WaitingAreas.Where(i =>
                    i.TruckEntry.TruckID == GetTruckinfo.TruckID && i.TruckEntry.status == false &&
                    i.TruckEntry.IsDeleted == false && i.TruckEntry.UnitID == getLocation).Count();
                if (User.IsInRole("Terminal Manager") || User.IsInRole("Admin"))
                {
                    CountCon = db.WaitingAreas.Where(i =>
                        i.TruckEntry.TruckID == GetTruckinfo.TruckID && i.TruckEntry.status == false &&
                        i.TruckEntry.IsDeleted == false).Count();
                }

                var getTruck = db.WaitingAreas.Where(i =>
                    i.TruckEntry.TruckID == GetTruckinfo.TruckID && i.TruckEntry.status == false &&
                    i.TruckEntry.IsDeleted == false && i.TruckEntry.UnitID == getLocation).FirstOrDefault();

                //  ViewBag.Truck = model.TruckID;
                if (CountCon > 0)

                {
                    var getwaitingArea = db.WaitingAreas
                        .Where(i => i.TruckEntryId == getTruck.TruckEntryId && i.ExitDate == null).FirstOrDefault();

                    if (getwaitingArea != null)
                    {
                        var getDeletewaiveTruck = db.Waivers
                            .Where(i => i.WaitingID == getwaitingArea.WaitingID && i.IsDeleted == true).Count();
                        var getwaiveTruck = db.Waivers
                            .Where(i => i.WaitingID == getwaitingArea.WaitingID && i.IsDeleted == false).Count();
                        if (getwaiveTruck > 0)
                        {
                            TempData["ErrorMessage"] = model.TruckNo + " Days Already waived";
                            return View("Index");
                        }
                        else if (getDeletewaiveTruck > 0)
                        {
                            ViewBag.TruckNumber = model.TruckNo;
                            //  ViewBag.Truck = model.TruckID;
                            return View("Index");
                        }
                        else
                        {
                            ViewBag.TruckNumber = model.TruckNo;
                            //  ViewBag.Truck = model.TruckID;
                            return View("Index");

                        }
                    }

                }
                else
                {
                    TempData["ErrorMessage"] = model.TruckNo + " not found";

                }
            }

            return View("Index");
        }

        public async Task<IActionResult> SearchContainerOld(ExitTruckViewModel model)
        {
            int userUnit = myHelper.getUserLocation();
            var truck = await db.TruckRegisters
                .FirstOrDefaultAsync(t => t.TruckNo == model.TruckNo && !t.IsDeleted);

            if (truck == null)
            {
                TempData["ErrorMessage"] = $"{model.TruckNo} not found";
                return View("Index");
            }

            var truckEntry = await db.TruckEntries
                .Include(e => e.Unit)
                .Include(e => e.TruckRegister)
                .Where(e => e.TruckID == truck.TruckID && !e.IsDeleted && !e.status)
                .OrderByDescending(e => e.DateCreated)
                .FirstOrDefaultAsync();

            if (truckEntry == null || (truckEntry.UnitID != userUnit && !User.IsInRole("Admin") &&
                                       !User.IsInRole("Terminal Manager")))
            {
                TempData["ErrorMessage"] = $"{model.TruckNo} not available at your location";
                return View("Index");
            }

            var waitingAreaEntry = await db.WaitingAreas
                .Include(w => w.TruckEntry)
                .Include(w => w.TruckEntry.TruckRegister)
                .FirstOrDefaultAsync(w => w.TruckEntryId == truckEntry.TruckEntryId && w.ExitDate == null);

            if (waitingAreaEntry == null)
            {
                TempData["ErrorMessage"] = $"Truck {model.TruckNo} has no open waiting area entry.";
                return View("Index");
            }

            var waiverAlreadyExists = await db.Waivers
                .AnyAsync(w => w.WaitingID == waitingAreaEntry.WaitingID && !w.IsDeleted);

            if (waiverAlreadyExists)
            {
                TempData["ErrorMessage"] = $"Days already waived for truck {model.TruckNo}.";
                return View("Index");
            }

            var waiverPageVM = new WaiverPageViewModel
            {
                TruckNo = model.TruckNo,
                TruckDetails = await db.TruckEntries
                    .Include(e => e.Unit)
                    .Include(e => e.TruckRegister)
                    .Where(e => e.TruckID == truck.TruckID && !e.IsDeleted && !e.status && e.UnitID == userUnit)
                    .ToListAsync(),

                WaitingAreaDetails = await db.WaitingAreas
                    .Include(w => w.TruckEntry).ThenInclude(e => e.TruckRegister)
                    .Where(w => w.TruckEntry.TruckID == truck.TruckID && w.TruckEntry.UnitID == userUnit &&
                                w.ExitDate == null)
                    .ToListAsync(),

                WaitingAreaDetails1 = waitingAreaEntry,

                WaiverDetails = await db.Waivers
                    .Include(w => w.TruckEntry).ThenInclude(t => t.TruckRegister)
                    .Include(w => w.CreatedBy)
                    .Include(w => w.Unit)
                    .Include(w => w.WaitingArea)
                    .Where(w => !w.IsDeleted && w.UnitID == userUnit)
                    .OrderByDescending(w => w.DateCreated)
                    .ToListAsync(),

                TrucksAtWaitingArea = await db.WaitingAreas
                    .Include(w => w.TruckEntry).ThenInclude(t => t.TruckRegister)
                    .Where(w => w.ExitDate == null && w.TruckEntry.UnitID == userUnit && !w.TruckEntry.status)
                    .ToListAsync(),

                Holidays = await db.publicHolidays
                    .Where(h => !h.IsDeleted)
                    .Select(h => h.PublicHolidayDate)
                    .ToListAsync(),

                UnitFreeDays = truckEntry.Unit.UnitFreeDays
            };

            return View("IndexOld", waiverPageVM);
        }


        public IActionResult AddWaiver(int Id, int TId)
        {
            ViewBag.TruckID = TId;
            ViewBag.WaitingID = Id;
            return PartialView("_AddWaiver");
        }
        
       

        [HttpPost]
        public async Task<IActionResult> AddWaiver(Waiver model)
        {
            var TruckDetails = db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId)
                .Include(i => i.TruckRegister).FirstOrDefault();
            var WaitingDetail = db.WaitingAreas.Where(i => i.WaitingID == model.WaitingID).FirstOrDefault();
            //  var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckID == TruckDetails.TruckID && i.IsDeleted == false).FirstOrDefault();
            DateTime StartDate = WaitingDetail.EntryDate;
            DateTime EndDate = DateTime.UtcNow;

            double days = 1 + (EndDate - StartDate).Days;
            if (model.WaivedDays > days)
            {
                TempData["ErrorMessage"] = "Waiver days for " + TruckDetails.TruckRegister.TruckNo +
                                           " cannot be higher than the number of days spend by Truck";
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var CheckWaiverEntry = db.Waivers.Where(i =>
                            i.TruckEntryId == model.TruckEntryId && i.WaitingID == model.WaitingID &&
                            i.IsDeleted == false)
                        .Count();
                    if (CheckWaiverEntry > 0)
                    {
                        TempData["ErrorMessage"] = "Truck Days Already Waived";
                    }
                    else
                    {
                        model.CreatedBy = myHelper.GetLoggedInuser();
                        model.UnitID = myHelper.getUserLocation();
                        db.Waivers.Add(model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Waiver of " + model.WaivedDays + "  Added";

                    }


                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }

            }

            return View("index");
        }

        [Authorize(Policy = "AmendWaiverPolicy")]
        public async Task<IActionResult> DeleteWaiver(int Id)
        {
            int getLocation = myHelper.getUserLocation();
            var CountCon = db.Waivers.Where(i => i.WaiverID == Id && i.IsDeleted == false && i.UnitID == getLocation)
                .Count();
            if (CountCon > 0)
            {
                var Getwaiver = db.Waivers.Where(i => i.WaiverID == Id).FirstOrDefault();
                var getTreuckEntry = db.TruckEntries.Where(i => i.TruckEntryId == Getwaiver.TruckEntryId)
                    .FirstOrDefault();
                if (getTreuckEntry.status == false)
                {
                    var getwaitarea = db.WaitingAreas
                        .Where(i => i.WaitingID == Getwaiver.WaitingID && i.ExitDate == null).Count();
                    if (getwaitarea > 0)
                    {
                        Getwaiver.IsDeleted = true;
                        Getwaiver.DateDeleted = DateTime.UtcNow;
                        Getwaiver.DeletedBy = myHelper.GetLoggedInuser();
                        await db.SaveChangesAsync();
                        TempData["Message"] = "  Removed successful";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Removed Not Successful, Truck already Exited";
                    }



                }
                else
                {
                    TempData["ErrorMessage"] = " Waiver cannot be  Removed, The Truck has already Exited the Terminal";
                }
            }

            return View("index");
        }

        public async Task<IActionResult> ViewWaivedReason(int Id)
        {
            var getReason = await db.Waivers.Where(i => i.WaiverID == Id).Select(i => i.Reason).FirstOrDefaultAsync();
            ViewBag.Reason = getReason;
            return PartialView("_ViewReason");
        }
        
        
    }

}
