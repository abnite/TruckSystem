using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Expressions;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.Services;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SettingsController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;
        private readonly UploadService _containerService;

        public SettingsController(TruckDbContext db, DataHelper myHelper, UploadService containerService)
        {
            this.db = db;
            this.myHelper = myHelper;
            _containerService = containerService;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public IActionResult ConditionType()
        {
            return View();
        }
        [Authorize]
        public IActionResult Unit()
        {
            return View();
        }
        public IActionResult WaiverSetting()
        {
            return View();
        }
        public IActionResult AddWaiverSettingDays()
        {

            WaiveDaysSetting NewUDays = new WaiveDaysSetting();
            return PartialView("addWaiverSetting", NewUDays);


        }
        [HttpPost]
        public async Task<IActionResult> AddWaiverSettingDays(WaiveDaysSetting Model)
        {
            var getDays = db.waiveDays.Where(i => i.status == true).FirstOrDefault();
            var count = db.waiveDays.Where(i => i.status == true).Count();
            if(count>0)
            {
                if (getDays.days == Model.days && getDays.status == true)
                {
                    TempData["ErrorMessage"] = Model.days + "  Already Active";
                }
                else
                {
                    Model.CreatedBy = myHelper.GetLoggedInuser();
                    Model.status = true;
                    db.waiveDays.Add(Model);
                    if (count > 0)
                    {
                        getDays.status = false;
                    }
                    await db.SaveChangesAsync();
                    TempData["Message"] = Model.days + "  Added";

                }
            }
            else
            {
                Model.CreatedBy = myHelper.GetLoggedInuser();
                Model.status = true;
                db.waiveDays.Add(Model);
                await db.SaveChangesAsync();
                TempData["Message"] = Model.days + "  Added";
            }
           
               
            return View("WaiverSetting");

            


        }

        public IActionResult ExtraDaysChargeSettings()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddCharge()
        {

            ExtraDaysCharge NewUDays = new ExtraDaysCharge();
            return PartialView("_AddCharge");


        }
        [HttpPost]
        public async Task<IActionResult> AddCharge(ExtraDaysCharge Model)
        {
            var getCharge = db.ExtraDaysCharges.Where(i => i.status == true).FirstOrDefault();
            var count = db.ExtraDaysCharges.Where(i => i.status == true).Count();
            if(count>0)
            {
                if (getCharge.Amount == Model.Amount && getCharge.status == true)
            {
                TempData["ErrorMessage"] = Model.Amount + "  Already Active";
            }
            else
            {
                Model.CreatedBy = myHelper.GetLoggedInuser();
                Model.status = true;
                db.ExtraDaysCharges.Add(Model);
                if (count > 0)
                {
                    getCharge.status = false;
                }
                await db.SaveChangesAsync();
                TempData["Message"] = Model.Amount + "  Added";

            }

            }
            else
            {
                Model.CreatedBy = myHelper.GetLoggedInuser();
                Model.status = true;
                db.ExtraDaysCharges.Add(Model);
                await db.SaveChangesAsync();
                TempData["Message"] = Model.Amount + "  Added";
            }
            

            return View("ExtraDaysChargeSettings");




        }

        [HttpGet]
        [Authorize]
        public IActionResult AddUnitNew()
        {

            Unit NewUnit = new Unit();
            return PartialView("_AddUnits", NewUnit);


        }
        [HttpGet]
        [Authorize]
        public IActionResult AddConditionType()
        {

            conditionTypes NewConditionType = new conditionTypes();
            return PartialView("_AddCondition", NewConditionType);


        }
        [HttpGet]
        public IActionResult AddUnit(int Id)
        {
            if (Id == 0)
            {
                Unit NewUnit = new Unit();
                return PartialView("_AddUnits", NewUnit);
            }
            else
            {
                var unit = db.Units.Where(i => i.UnitID == Id).FirstOrDefault();
                return PartialView("_AddUnits", unit);
            }

        }
        [HttpPost]
        public async Task<IActionResult> AddUnit(int Id, Unit Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    if(db.Units.Any(i=>i.UnitName.Equals(Model.UnitName)))
                    {
                        TempData["ErrorMessage"] = Model.UnitName + "already exists";
                    }
                    else
                    {
                       Model.CreatedBy = myHelper.GetLoggedInuser();
                        db.Units.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.UnitName + " Units Added";
                    }
                }
                return View("Unit");
               
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var unit = db.Units.Where(i => i.UnitID == Id).FirstOrDefault();
                    if (db.Units.Any(i => i.UnitName.Equals(Model.UnitName) && i.UnitFreeDays.Equals(Model.UnitFreeDays)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Unit Name already Exist or Same with current Name";
                    }
                    else
                    {
                        unit.UnitName = Model.UnitName;
                        unit.UnitFreeDays = Model.UnitFreeDays;
                        unit.EntryType = Model.EntryType;
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.UnitName + " Unit Edited Successfully";
                    }
                }
                return View("Unit");

            }

            
        }
        
        [HttpPost]
        public async Task<IActionResult> AddConditionType(int Id, conditionTypes Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    if(db.conditionalTypes.Any(i=>i.conditionType.Equals(Model.conditionType)))
                    {
                        TempData["ErrorMessage"] = Model.conditionType + "already exists";
                    }
                    else
                    {
                        Model.AddedBy = myHelper.GetLoggedInuser();
                        db.conditionalTypes.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.conditionType + " Units Added";
                    }
                }
                return View("ConditionType");
               
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var conditionType = db.conditionalTypes.Where(i => i.conditionTypeID == Id).FirstOrDefault();
                    if (db.conditionalTypes.Any(i => i.conditionType.Equals(Model.conditionType)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Type  already Exist or Same with current Name";
                    }
                    else
                    {
                        conditionType.conditionType = Model.conditionType;
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.conditionType + "  Edited Successfully";
                    }
                }
                return View("ConditionType");

            }

            
        }
        public async Task<IActionResult> _deleteUnit(int Id)
        {
            var Unit = db.Units.Where(i => i.UnitID == Id).FirstOrDefault();
            Unit.IsDeleted = true;
            Unit.DateDeleted = DateTime.UtcNow;
            Unit.DeletedBy = myHelper.GetLoggedInuser();
            await db.SaveChangesAsync();
            TempData["Message"] = Unit.UnitName + " Unit Deleted Successfully";
            return View("Unit");
        }

        [Authorize]
        public IActionResult WayBillRecipient()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddRecipient(int Id)
        {
            if (Id == 0)
            {
                WayBillMailRecipient recipient = new WayBillMailRecipient();
                return PartialView("_AddRecipient", recipient);
            }
            else
            {
                var recipient = db.wayBillMailRecipients.Where(i => i.wayBillRecipientID == Id).FirstOrDefault();
                return PartialView("_AddRecipient", recipient);
            }

        }

        [HttpPost]
        public async Task<IActionResult> AddRecipient(int Id, WayBillMailRecipient Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    if (db.wayBillMailRecipients.Any(i => i.Email.Equals(Model.Email)))
                    {
                        TempData["ErrorMessage"] = Model.Email + " Address already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        db.wayBillMailRecipients.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.First_Name + " with email "+ Model.Email+"  Added";
                    }
                }
                return View("WayBillRecipient");

            }
            else
            {
                if (ModelState.IsValid)
                {
                    var recipient = db.wayBillMailRecipients.Where(i => i.wayBillRecipientID == Id).FirstOrDefault();
                    if (db.wayBillMailRecipients.Any(i => i.Email.Equals(Model.Email)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Email already Exist";
                    }
                    else
                    {
                        recipient.First_Name = Model.First_Name;
                        recipient.Last_Name = Model.Last_Name;
                        recipient.Email  = Model.Email;
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.Email + "  Edited Successfully";
                    }
                }
                return View("WayBillRecipient");

            }


        }

        public async Task<IActionResult> _deleteRecipient(int Id)
        {
            var recipient = db.wayBillMailRecipients.Where(i => i.wayBillRecipientID == Id).FirstOrDefault();
            recipient.IsDeleted = true;
            recipient.DateDeleted = DateTime.UtcNow;
            recipient.DeletedBy = myHelper.GetLoggedInuser();
            await db.SaveChangesAsync();
            TempData["Message"] = recipient.Email + "  Deleted Successfully";
            return View("WayBillRecipient");
        }

        [HttpGet]
        public IActionResult ByPassDays()
        {
            return View("ByPassDays");

        }
        [HttpGet]
        public IActionResult EditByPassDays(int Id)
        {
            if (Id == 0)
            {
                ByPassDays byPassDays = new ByPassDays();
                return PartialView("_UpdateByPass", byPassDays);
            }
            else
            {
                var byPassDay = db.ByPassDays.Where(i => i.ByPassDaysID == Id).FirstOrDefault();
                return PartialView("_UpdateByPass", byPassDay);
            }

        }

        [HttpPost]
        public async Task<IActionResult> UpdateByPassDays(int Id, ByPassDays model)
        {
           
                if (ModelState.IsValid)
                {
                    var byPassDay = db.ByPassDays.FirstOrDefault();
                    byPassDay.ByPass = model.ByPass;
                    await db.SaveChangesAsync();
                }
                TempData["Message"] = " By Pass Updated Successfully";
                

            

            return View("ByPassDays");

        }

        //Add Public Holidays
        [Authorize]
        public IActionResult PublicHoliday()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddPublicHoliday(int Id)
        {
            if (Id == 0)
            {
                PublicHoliday publicHoliday = new PublicHoliday();
                return PartialView("_AddPublicHoliday", publicHoliday);
            }
            else
            {
                var publicHoliday = db.publicHolidays.Where(i => i.publicHolidayId == Id).FirstOrDefault();
                return PartialView("_AddPublicHoliday", publicHoliday);
            }

        }

        [HttpPost]
        public async Task<IActionResult> AddPublicHoliday(int Id, PublicHoliday Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    if (db.publicHolidays.Any(i => i.PublicHolidayName.Equals(Model.PublicHolidayName) && i.PublicHolidayDate.Equals(Model.PublicHolidayDate)))
                    {
                        TempData["ErrorMessage"] = Model.PublicHolidayName + " Address already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        db.publicHolidays.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.PublicHolidayName + " with Date " + Model.PublicHolidayDate + "  Added Successful";
                    }
                }
                return View("PublicHoliday");

            }
            else
            {
                if (ModelState.IsValid)
                {
                    var publicHoliday = db.publicHolidays.Where(i => i.publicHolidayId == Id).FirstOrDefault();
                    if (db.publicHolidays.Any(i => i.PublicHolidayName.Equals(Model.PublicHolidayName) && i.PublicHolidayDate.Equals(Model.PublicHolidayDate)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Public Holiday already Exist";
                    }
                    else
                    {
                        publicHoliday.PublicHolidayName = Model.PublicHolidayName;
                        publicHoliday.PublicHolidayDate = Model.PublicHolidayDate;
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.PublicHolidayName + "  Edited Successfully";
                    }
                }
                return View("PublicHoliday");

            }


        }

        public async Task<IActionResult> _deletePublicHoliday(int Id)
        {
            var publicHoliday = db.publicHolidays.Where(i => i.publicHolidayId == Id).FirstOrDefault();
            publicHoliday.IsDeleted = true;
            publicHoliday.DateDeleted = DateTime.UtcNow;
            publicHoliday.DeletedBy = myHelper.GetLoggedInuser();
            await db.SaveChangesAsync();
            TempData["Message"] = publicHoliday.PublicHolidayName + "  Deleted Successfully";
            return View("WayBillRecipient");
        }
        //End Public Holidays

        [HttpGet]
        public IActionResult RetriveDeletedTruck()
        {
            return View();
        } 
        
        public async Task<IActionResult> RecoverDeletedTruck(int id)
        {
            var getTruck = await db.TruckRegisters.Where(i => i.TruckID == id).FirstOrDefaultAsync();
            getTruck.IsDeleted = false;
            getTruck.DateDeleted = null;
            getTruck.DeletedBy = null;
            getTruck.IsAvailable = true;
            getTruck.DeleteReason = null;
            TempData["Message"] = getTruck.TruckNo + "  Recover Successfully";
            await db.SaveChangesAsync();
            return View("RetriveDeletedTruck");
        }
        
        public async Task<IActionResult> RecoverDeletedDriver(int id)
        {
            var getDriver = await db.Drivers.Where(i => i.DriverID == id).FirstOrDefaultAsync();
            getDriver.IsDeleted = false;
            getDriver.DateDeleted = null;
            getDriver.DeletedBy = null;
            getDriver.DeleteReason = null;
            TempData["Message"] = getDriver.FirstName +" "+getDriver.FirstName  + "  Recover Successfully";
            return View("RetriveDeletedTruck");
        }

        public IActionResult UploadContainers()
        {
            return View();
        }
        
        
        [HttpPost]
        public async Task<IActionResult> UploadContainers(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Please select a file." });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Only Excel files (.xlsx) are allowed." });
            }

            using (var stream = file.OpenReadStream())
            {
                var (successCount, errorCount, errors) = await _containerService.UploadContainersFromExcelAsync(stream);

                return Json(new
                {
                    success = true,
                    successCount,
                    errorCount,
                    errors
                });
            }
        }
        
        
        public IActionResult UploadTrucks()
        {
            return View();
        }
        
        
        [HttpPost]
        public async Task<IActionResult> UploadTrucks(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Please select a file." });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Only Excel files (.xlsx) are allowed." });
            }

            using (var stream = file.OpenReadStream())
            {
                var (successCount, errorCount, errors) = await _containerService.UploadTrucksFromExcelAsync(stream);

                return Json(new
                {
                    success = true,
                    successCount,
                    errorCount,
                    errors
                });
            }
        }
        
        [HttpGet]
        public IActionResult UploadDrivers()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> UploadDrivers(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Please select a file." });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Only Excel files (.xlsx) are allowed." });
            }

            using (var stream = file.OpenReadStream())
            {
                var (successCount, errorCount, errors) = await _containerService.UploadDriversFromExcelAsync(stream);

                return Json(new
                {
                    success = true,
                    successCount,
                    errorCount,
                    errors
                });
            }
        }


        #region TerminalTransitConfig
        // GET: TerminalTransitConfig
        public async Task<IActionResult> TerminalTransitConfig()
        {
            var configs = await db.TerminalTransitConfigs
                .Include(c => c.OriginTerminal)
                .Include(c => c.DestinationTerminal)
                .OrderBy(c => c.OriginTerminal.UnitName)
                .ThenBy(c => c.DestinationTerminal.UnitName)
                .ToListAsync();
            
            return View(configs);
        }
        
         // GET: TerminalTransitConfig/Create
    public async Task<IActionResult> TerminalTransitConfigCreate()
    {
        await LoadTerminals();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TerminalTransitConfigCreate(TerminalTransitConfig config)
    {
        if (ModelState.IsValid)
        {
            // Check for duplicate configuration
            var exists = await db.TerminalTransitConfigs
                .AnyAsync(c => c.OriginTerminalId == config.OriginTerminalId && 
                             c.DestinationTerminalId == config.DestinationTerminalId);
            
            if (exists)
            {
                ModelState.AddModelError("", "Configuration for these terminals already exists");
            }
            else
            {
                config.UpdatedBy = myHelper.GetLoggedInuser().ToString();
                config.AddedBy = myHelper.GetLoggedInuser();
                config.LastUpdated = DateTime.Now;
                
                db.Add(config);
                await db.SaveChangesAsync();
           
                TempData["SuccessMessage"] = "Transit configuration added successfully!";
                return RedirectToAction(nameof(TerminalTransitConfig));
            }
        }

        await LoadTerminals();
        return View(config);
    }

    // GET: TerminalTransitConfig/Edit/5
    public async Task<IActionResult> TerminalTransitConfigEdit(Guid? id)
    {
        if (id == null) return NotFound();
        
        var config = await db.TerminalTransitConfigs.FindAsync(id);
        if (config == null) return NotFound();
        
        await LoadTerminals();
        return View(config);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TerminalTransitConfigEdit(Guid id, TerminalTransitConfig config)
    {
        if (id != config.Id) return NotFound();
        
        if (ModelState.IsValid)
        {
            try
            {
                config.UpdatedBy = db.GetLoggedInuser();
                config.LastUpdated = DateTime.Now;
                
                db.Update(config);
                await db.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Transit configuration updated successfully!";
                return RedirectToAction(nameof(TerminalTransitConfig));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConfigExists(config.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }
        
        await LoadTerminals();
        return View(config);
    }

    private bool ConfigExists(Guid id)
    {
        return db.TerminalTransitConfigs.Any(e => e.Id == id);
    }

    private async Task LoadTerminals()
    {
        ViewBag.Terminals = await db.Units
            .Where(u => u.UnitName.Contains("Terminal"))
            .OrderBy(u => u.UnitName)
            .ToListAsync();
    }
        

        #endregion
    }
}
