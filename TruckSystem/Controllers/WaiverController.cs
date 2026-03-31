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

namespace TruckSystem.Controllers
{
    [Authorize(Policy = "AddWaiverPolicy")]
    public class WaiverController : Controller
    {
        private readonly TruckDbContext _db;
        private readonly DataHelper _dataHelper;
        private readonly GenerateClass _payableNight;

        public WaiverController(TruckDbContext db, DataHelper dataHelper, GenerateClass payableNight)
        {
            _db = db;
            _dataHelper = dataHelper;
            _payableNight = payableNight;
        }


        public async Task<IActionResult> Index_1234(string truckNo = null)
        {
            var userName = User.Identity.Name;
            var userInfo = await _db.Users.FirstOrDefaultAsync(i => i.UserName == userName);
            if (userInfo == null) return NotFound();

            var model = new ExitTruckViewModel { TruckNo = truckNo };

            if (!string.IsNullOrEmpty(truckNo))
            {
                var truck = await _db.TruckRegisters
                    .FirstOrDefaultAsync(i => i.TruckNo == truckNo && !i.IsDeleted);

                if (truck != null)
                {
                    model.WaitingAreaDetails = await _db.WaitingAreas
                        .Include(i => i.TruckEntry)
                        .Include(i => i.TruckEntry.TruckRegister)
                        .Where(i => i.TruckEntry.TruckID == truck.TruckID &&
                                    i.TruckEntry.UnitID == userInfo.Location &&
                                    i.ExitDate == null)
                        .ToListAsync();
                }
            }

            model.AllTrucksInWaitingArea = await _db.WaitingAreas
                .Include(i => i.TruckEntry)
                .Include(i => i.TruckEntry.TruckRegister)
                .Where(i => i.ExitDate == null &&
                            i.TruckEntry.UnitID == userInfo.Location &&
                            !i.TruckEntry.status)
                .ToListAsync();

            model.WaiverDetails = await _db.Waivers
                .Include(i => i.TruckEntry.TruckRegister)
                .Include(i => i.CreatedBy)
                .Include(i => i.Unit)
                .Include(i => i.WaitingArea)
                .Where(i => !i.IsDeleted && i.UnitID == userInfo.Location)
                .OrderBy(i => i.DateCreated)
                .ToListAsync();

            model.Holidays = await _db.publicHolidays
                .Where(i => !i.IsDeleted)
                .Select(i => i.PublicHolidayDate)
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Index12(string truckNo = null, int pageIndex = 1, int pageSize = 20,
            string searchTerm = "")
        {
            var userName = User.Identity.Name;
            var userInfo = await _db.Users.FirstOrDefaultAsync(i => i.UserName == userName);
            if (userInfo == null) return NotFound();

            var model = new ExitTruckViewModel
            {
                TruckNo = truckNo,
                SearchTerm = searchTerm
            };

            if (!string.IsNullOrEmpty(truckNo))
            {
                var truck = await _db.TruckRegisters
                    .FirstOrDefaultAsync(i => i.TruckNo == truckNo && !i.IsDeleted);

                if (truck != null)
                {
                    model.WaitingAreaDetails = await _db.WaitingAreas
                        .Include(i => i.TruckEntry)
                        .Include(i => i.TruckEntry.TruckRegister)
                        .Where(i => i.TruckEntry.TruckID == truck.TruckID &&
                                    i.TruckEntry.UnitID == userInfo.Location &&
                                    i.ExitDate == null)
                        .ToListAsync();
                }
            }

            model.AllTrucksInWaitingArea = await _db.WaitingAreas
                .Include(i => i.TruckEntry)
                .Include(i => i.TruckEntry.TruckRegister)
                .Include(i => i.TruckEntry.Unit)
                .Where(i => i.ExitDate == null &&
                            i.TruckEntry.UnitID == userInfo.Location &&
                            !i.TruckEntry.status && !i.TruckEntry.IsDeleted)
                .ToListAsync();

            // Paginate the waiver details with search
            var waiverQuery = _db.Waivers
                .Include(i => i.TruckEntry.TruckRegister)
                .Include(i => i.CreatedBy)
                .Include(i => i.Unit)
                .Include(i => i.WaitingArea)
                .Where(i => !i.IsDeleted && i.UnitID == userInfo.Location);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                waiverQuery = waiverQuery.Where(w =>
                    w.TruckEntry.TruckRegister.TruckNo.ToLower().Contains(searchTerm) ||
                    w.CreatedBy.FirstName.ToLower().Contains(searchTerm) ||
                    w.Unit.UnitName.ToLower().Contains(searchTerm) ||
                    w.Reason.ToLower().Contains(searchTerm));
            }

            waiverQuery = waiverQuery.OrderByDescending(i => i.DateCreated);

            model.PaginatedWaiverDetails = await ApplicationClass.PaginatedList<Waiver>.CreateAsync(
                waiverQuery, pageIndex, pageSize);

            model.Holidays = await _db.publicHolidays
                .Where(i => !i.IsDeleted)
                .Select(i => i.PublicHolidayDate)
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Index(string[] truckNos = null, int pageIndex = 1, int pageSize = 20,
            string searchTerm = "")
        {
            // 1. Get current user and location
            var userName = User.Identity.Name;
            var userInfo = await _db.Users
                .FirstOrDefaultAsync(u => u.UserName == userName);
            if (userInfo == null)
                return NotFound();

            // 2. Build view‐model with selected truck nos and search term
            var model = new ExitTruckViewModel
            {
                SelectedTruckNos = truckNos ?? Array.Empty<string>(),
                SearchTerm = searchTerm
            };

            /* model.AvailableTruckNos = await _db.WaitingAreas
                 .Where(w =>
                     w.TruckEntry.UnitID == userInfo.Location
                     && w.ExitDate == null
                     && !w.TruckEntry.IsDeleted
                     && !w.TruckEntry.status)
                 .Select(w => w.TruckEntry.TruckRegister.TruckNo)
                 .Distinct()
                 .ToListAsync();*/

            // 4️⃣ Only load detailed waiting rows if the user picked trucks
            if (model.SelectedTruckNos.Any())
            {
                model.WaitingAreaDetails = await _db.WaitingAreas
                    .Include(w => w.TruckEntry)
                    .ThenInclude(te => te.TruckRegister)
                    .Include(w => w.TruckEntry.Unit)
                    .Where(w => w.TruckEntry.IsDeleted == false &&
                                w.TruckEntry.UnitID == userInfo.Location
                                && w.ExitDate == null
                                && model.SelectedTruckNos
                                    .Contains(w.TruckEntry.TruckRegister.TruckNo))
                    .ToListAsync();
            }
            else
            {
                model.WaitingAreaDetails = new List<WaitingArea>();
            }

            // 4. Populate the master list for the multiselect dropdown
            model.AllTrucksInWaitingArea = await _db.WaitingAreas
                .Include(w => w.TruckEntry)
                .ThenInclude(te => te.TruckRegister)
                .Include(w => w.TruckEntry.Unit)
                .Where(w => w.TruckEntry.UnitID == userInfo.Location
                            && w.ExitDate == null
                            && !w.TruckEntry.status
                            && !w.TruckEntry.IsDeleted)
                .ToListAsync();

            // 5. Build the waiver history query with optional search
            var waiverQuery = _db.Waivers
                .Include(w => w.TruckEntry.TruckRegister)
                .Include(w => w.CreatedBy)
                .Include(w => w.Unit)
                .Include(w => w.WaitingArea)
                .Where(w => !w.IsDeleted
                            && w.UnitID == userInfo.Location);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var term2 = searchTerm.ToLower();
                waiverQuery = waiverQuery.Where(w =>
                    w.TruckEntry.TruckRegister.TruckNo
                        .ToLower().Contains(term2) ||
                    w.CreatedBy.FirstName
                        .ToLower().Contains(term2) ||
                    w.Unit.UnitName
                        .ToLower().Contains(term2) ||
                    w.Reason
                        .ToLower().Contains(term2));
            }

            waiverQuery = waiverQuery.OrderByDescending(w => w.DateCreated);

            // 6. Apply pagination
            model.PaginatedWaiverDetails = await ApplicationClass
                .PaginatedList<Waiver>
                .CreateAsync(waiverQuery, pageIndex, pageSize);

            // 7. Load public holidays
            model.Holidays = await _db.publicHolidays
                .Where(h => !h.IsDeleted)
                .Select(h => h.PublicHolidayDate)
                .ToListAsync();

            return View(model);
        }




        [HttpPost]
        public async Task<IActionResult> SearchContainer(ExitTruckViewModel model)
        {
            if (string.IsNullOrEmpty(model.TruckNo))
            {
                TempData["ErrorMessage"] = "Please enter a truck number";
                return RedirectToAction("Index");
            }

            var userLocation = _dataHelper.getUserLocation();
            var truck = await _db.TruckRegisters
                .FirstOrDefaultAsync(i => i.TruckNo == model.TruckNo && !i.IsDeleted);

            if (truck == null)
            {
                TempData["ErrorMessage"] = $"{model.TruckNo} not found";
                return RedirectToAction("Index");
            }

            var waitingAreaCount = await _db.WaitingAreas
                .CountAsync(i => i.TruckEntry.TruckID == truck.TruckID &&
                                 !i.TruckEntry.status &&
                                 !i.TruckEntry.IsDeleted &&
                                 i.TruckEntry.UnitID == userLocation);

            if (waitingAreaCount == 0)
            {
                TempData["ErrorMessage"] = $"{model.TruckNo} not found in waiting area";
                return RedirectToAction("Index");
            }

            var waitingArea = await _db.WaitingAreas
                .FirstOrDefaultAsync(i => i.TruckEntry.TruckID == truck.TruckID &&
                                          !i.TruckEntry.status &&
                                          !i.TruckEntry.IsDeleted &&
                                          i.TruckEntry.UnitID == userLocation);

            var waiverExists = await _db.Waivers
                .AnyAsync(i => i.WaitingID == waitingArea.WaitingID && !i.IsDeleted);

            if (waiverExists)
            {
                TempData["ErrorMessage"] = $"{model.TruckNo} days already waived";
            }

            return RedirectToAction("Index", new { truckNo = model.TruckNo });
        }

        public async Task<IActionResult> AddWaiver(int id, int tId)
        {
            var truckDetails = await _db.TruckEntries
                .Include(i => i.TruckRegister)
                .Include(i => i.Unit)
                .FirstOrDefaultAsync(i => i.TruckEntryId == tId && !i.status);

            var waitingDetails = await _db.WaitingAreas
                .FirstOrDefaultAsync(i => i.WaitingID == id && i.ExitDate == null);

            if (truckDetails == null || waitingDetails == null)
            {
                return NotFound();
            }

            var countTruckWaitingEntry = await _db.WaitingAreas
                .Where(i => i.TruckEntryId == tId && i.ExitDate != null)
                .ToListAsync();

            var startDate = waitingDetails.EntryDate.Date;
            var endDate = DateTime.UtcNow.Date;
            var days = (endDate - startDate).Days;
            var countDays = countTruckWaitingEntry.Sum(c => c.DaysSpent);
            var freeDays = truckDetails.Unit.UnitFreeDays;

            if (countDays >= freeDays) freeDays = 0;

            var payableNights = await _payableNight.GetNumberOfNights(startDate, endDate);
            var payableDays = payableNights - freeDays;
            payableDays = Math.Max(payableDays, 0);

            var viewModel = new WaiverViewModel
            {
                TruckNo = truckDetails.TruckRegister.TruckNo,
                DaysSpent = days,
                PayableDays = payableDays,
                TruckEntryId = tId,
                WaitingID = id
            };

            return PartialView("_AddWaiver", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddWaiver(Waiver model)
        {
            var truckDetails = await _db.TruckEntries
                .Include(i => i.TruckRegister)
                .FirstOrDefaultAsync(i => i.TruckEntryId == model.TruckEntryId);

            var waitingDetails = await _db.WaitingAreas
                .FirstOrDefaultAsync(i => i.WaitingID == model.WaitingID);

            if (truckDetails == null || waitingDetails == null)
            {
                return NotFound();
            }

            var startDate = waitingDetails.EntryDate;
            var endDate = DateTime.UtcNow;
            var days = 1 + (endDate - startDate).Days;

            if (model.WaivedDays > days)
            {
                TempData["ErrorMessage"] =
                    $"Waiver days for {truckDetails.TruckRegister.TruckNo} cannot be higher than the number of days spent by truck";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Error: Check your inputs again";
                return RedirectToAction("Index");
            }

            var waiverExists = await _db.Waivers
                .AnyAsync(i => i.TruckEntryId == model.TruckEntryId &&
                               i.WaitingID == model.WaitingID &&
                               !i.IsDeleted);

            if (waiverExists)
            {
                TempData["ErrorMessage"] = "Truck days already waived";
                return RedirectToAction("Index");
            }

            model.CreatedBy = _dataHelper.GetLoggedInuser();
            model.UnitID = _dataHelper.getUserLocation();
            model.DateCreated = DateTime.UtcNow;

            _db.Waivers.Add(model);
            await _db.SaveChangesAsync();

            TempData["Message"] = $"Waiver of {model.WaivedDays} days added";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult BulkWaive(List<int> waitingIds)
        {
            if (waitingIds == null || !waitingIds.Any())
                return RedirectToAction("Index");

            var vm = new BulkWaiverViewModel
            {
                SelectedWaitingIds = waitingIds
            };
            return View(vm);
        }

        // Process the bulk waiver
        [HttpPost]
        public async Task<IActionResult> BulkWaive(BulkWaiverViewModel model)
        {
            var userLocation = _dataHelper.getUserLocation();
            var user = _dataHelper.GetLoggedInuser();

            var nowUtc = DateTime.UtcNow;

            // Fetch all relevant waiting entries with their TruckEntry
            var waitings = await _db.WaitingAreas
                .Include(w => w.TruckEntry)
                .ThenInclude(te => te.TruckRegister)
                .Include(w => w.TruckEntry.Unit)
                .Where(w =>
                    model.SelectedWaitingIds.Contains(w.WaitingID) &&
                    w.ExitDate == null &&
                    !w.TruckEntry.status &&
                    !w.TruckEntry.IsDeleted)
                .ToListAsync();

            var waiversToAdd = new List<Waiver>();
            var skippedMessages = new List<string>();

            foreach (var w in waitings)
            {
                // Calculate days spent
                var daysSpent = (nowUtc.Date - w.EntryDate.Date).Days + 1;

                /* // Prevent over-waiving:
                 if (model.WaivedDays > daysSpent)
                     continue;  // or collect errors*/

                if (model.WaivedDays > daysSpent)
                {
                    skippedMessages.Add(
                        $"Waiver skipped for {w.TruckEntry.TruckRegister.TruckNo} — waived days exceed days spent.");
                    continue;
                }



                // Make sure there isn’t already a waiver
                var exists = await _db.Waivers.AnyAsync(x =>
                    !x.IsDeleted &&
                    x.WaitingID == w.WaitingID &&
                    x.TruckEntryId == w.TruckEntry.TruckEntryId);
                if (exists)
                {
                    skippedMessages.Add($"Waiver skipped for {w.TruckEntry.TruckRegister.TruckNo} — already waived.");
                    continue;
                }

                waiversToAdd.Add(new Waiver
                {
                    WaitingID = w.WaitingID,
                    TruckEntryId = w.TruckEntry.TruckEntryId,
                    WaivedDays = model.WaivedDays,
                    Reason = model.Reason,
                    DateCreated = nowUtc,
                    UnitID = userLocation,
                    CreatedBy = user
                });
            }

            if (waiversToAdd.Any())
            {
                _db.Waivers.AddRange(waiversToAdd);
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Waived {model.WaivedDays} days for {waiversToAdd.Count} truck(s).";
            }

            if (skippedMessages.Any())
            {
                TempData["ErrorMessage"] = string.Join("<br/>", skippedMessages);
            }
            else if (!waiversToAdd.Any())
            {
                TempData["ErrorMessage"] = "No waivers applied (maybe duplicates or invalid entries).";
            }

            return RedirectToAction("Index");
        }

        [Authorize(Policy = "AmendWaiverPolicy")]
        public async Task<IActionResult> DeleteWaiver(int id)
        {
            var userLocation = _dataHelper.getUserLocation();
            var waiver = await _db.Waivers
                .FirstOrDefaultAsync(i => i.WaiverID == id && !i.IsDeleted && i.UnitID == userLocation);

            if (waiver == null)
            {
                TempData["ErrorMessage"] = "Waiver not found";
                return RedirectToAction("Index");
            }

            var truckEntry = await _db.TruckEntries
                .FirstOrDefaultAsync(i => i.TruckEntryId == waiver.TruckEntryId);

            if (truckEntry == null)
            {
                TempData["ErrorMessage"] = "Truck entry not found";
                return RedirectToAction("Index");
            }

            if (truckEntry.status)
            {
                TempData["ErrorMessage"] = "Waiver cannot be removed, the truck has already exited the terminal";
                return RedirectToAction("Index");
            }

            var waitingAreaExists = await _db.WaitingAreas
                .AnyAsync(i => i.WaitingID == waiver.WaitingID && i.ExitDate == null);

            if (!waitingAreaExists)
            {
                TempData["ErrorMessage"] = "Removal not successful, truck already exited";
                return RedirectToAction("Index");
            }

            waiver.IsDeleted = true;
            waiver.DateDeleted = DateTime.UtcNow;
            waiver.DeletedBy = _dataHelper.GetLoggedInuser();

            await _db.SaveChangesAsync();
            TempData["Message"] = "Waiver removed successfully";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ViewWaivedReason(int id)
        {
            var reason = await _db.Waivers
                .Where(i => i.WaiverID == id)
                //.Select(i => i.Reason)
                .FirstOrDefaultAsync();

            return PartialView("_ViewReason", reason);
        }
    }
}