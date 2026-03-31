using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;


// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    
    [Authorize(Roles = "Admin,Operation")]
    public class TruckRegisterController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public TruckRegisterController(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {

            return View();
        }
        
        public IActionResult Index2()
        {

            return View();
        }
        public IActionResult Country()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddCountry(int Id)
        {
            if(Id>0)
            {
                var unit = db.Country.Where(i => i.CountryID == Id).FirstOrDefault();
                return PartialView("AddCountry", unit);
               
               
            }
            else
            {
                return PartialView("AddCountry");
            }
            
        }

        [HttpPost]
        public async Task<IActionResult> AddCountry(int Id, Country Model)
        {
            if(Id==0)
            {
                if (ModelState.IsValid)
                {
                    if (db.Country.Any(i => i.CountryName.Equals(Model.CountryName.ToUpper())))
                    {
                        TempData["ErrorMessage"] = Model.CountryName + "already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.CountryName = Model.CountryName.ToUpper();
                        db.Country.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Country " + Model.CountryName + "  Added";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var country = db.Country.Where(i => i.CountryID == Id).FirstOrDefault();
                    if (db.Country.Any(i => i.CountryName.Equals(Model.CountryName.ToUpper())))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Country Name already Exist or Same with current Name";
                    }
                    else
                    {
                        country.CountryName = Model.CountryName;

                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.CountryName + " Edited Successfully";
                    }
                }
            }


            
            return View("Country");
        }

        [HttpGet]
        public IActionResult DeleteCountry(int Id)
        {
            return PartialView("DeleteCountry");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCountry(int Id, DeleteViewModel Model)
        {
            if (Id != 0)
            {
            
                if (ModelState.IsValid)
                {
                    var country = db.Country.Where(i => i.CountryID == Id).FirstOrDefault();
                    if(db.TruckRegisters.Any(i=>i.CountryID==country.CountryID))
                    {
                        TempData["ErrorMessage"] = country.CountryName + "Cannot be deleted it has already been Assigned to a Truck";
                    }
                    else
                    {
                        country.DeleteReason = Model.DeleteReason;
                        country.IsDeleted = true;
                        country.DateDeleted = DateTime.UtcNow;
                        country.DeletedBy = myHelper.GetLoggedInuser();

                        await db.SaveChangesAsync();
                        TempData["Message"] = country.CountryName + " deleted Successfully";

                    }
                 
                       
                    
                }
            }
           return View("Country");
        }

        //Add Truck Controller
        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpGet]
        public IActionResult AddTruck(int Id)
        {
            if (Id > 0)
            {
                var Truck = db.TruckRegisters.Where(i => i.TruckID == Id).FirstOrDefault();
                return PartialView("EditTruck", Truck);


            }
            else
            {
                return PartialView("AddTruck");
            }

        }

        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddTruck(int Id, TruckRegister Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    var truckNoRaw = Model.TruckNo;
                    var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                    
                    if (db.TruckRegisters.Any(i => i.TruckNo.Equals(truckNo)))
                    {
                        TempData["ErrorMessage"] = Model.TruckNo + "already exists";
                        return View("index");
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                       
                        Model.TruckNo = truckNo;
                        db.TruckRegisters.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Country " + Model.TruckNo + "  Added";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Truck = db.TruckRegisters.Where(i => i.TruckID == Id).FirstOrDefault();
                    //if (db.TruckRegisters.Any(i => i.TruckNo.Equals(Model.TruckNo.ToUpper())))
                    //{
                    //    //ViewBag.Exist = Model.DepartName + "";
                    //    TempData["ErrorMessage"] = " Cannot Edit, Country Name already Exist or Same with current Name";
                    //}
                    //else
                    //{
                    var truckNoRaw = Model.TruckNo;
                    var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                    
                    Truck.TruckNo = truckNo;
                    Truck.AxleType = Model.AxleType;
                    Truck.colour = Model.colour;
                    Truck.CountryID = Model.CountryID;

                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.TruckNo + " Edited Successfully";
                  //  }
                }
            }



            return View("index");
        }

        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> EditTruck(int Id, TruckRegister Model)
        {
            if (Model.TruckID == 0)
            {
                if (ModelState.IsValid)
                {
                    
                    var truckNoRaw = Model.TruckNo;
                    var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                    if (db.TruckRegisters.Any(i => i.TruckNo.Equals(truckNo)))
                    {
                        TempData["ErrorMessage"] = Model.TruckNo + "already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.TruckNo = truckNo;
                       // Model.TruckNo = Model.TruckNo.ToUpper();
                        db.TruckRegisters.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Country " + Model.TruckNo + "  Added";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Truck = db.TruckRegisters.Where(i => i.TruckID == Model.TruckID).FirstOrDefault();
                    //if (db.TruckRegisters.Any(i => i.TruckNo.Equals(Model.TruckNo.ToUpper())))
                    //{
                    //    //ViewBag.Exist = Model.DepartName + "";
                    //    TempData["ErrorMessage"] = " Cannot Edit, Country Name already Exist or Same with current Name";
                    //}
                    //else
                    //{
                    var truckNoRaw = Model.TruckNo;
                    var truckNo = new string(truckNoRaw.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
                    Truck.TruckNo =truckNo;
                    Truck.AxleType = Model.AxleType;
                    Truck.colour = Model.colour;
                    Truck.CountryID = Model.CountryID;

                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.TruckNo + " Edited Successfully";
                  //  }
                }
            }



            return View("index");
        }
        
        [Authorize(Policy = "DeleteTruckRegistrationPolicy")]
        [HttpGet]
        public IActionResult DeleteRegistedTruck(int Id)
        {
            return PartialView("DeleteRegisteredTruck");
        }
        
        [Authorize(Policy = "DeleteTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> DeleteRegistedTruck(int Id, DeleteViewModel Model)
        {
            if (Id != 0)
            {

                if (ModelState.IsValid)
                {
                    var Truck = db.TruckRegisters.Where(i => i.TruckID == Id).FirstOrDefault();
                    if(db.TruckEntries.Any(i=>i.TruckID==Id && i.IsDeleted==false && i.status==false))
                    {
                        TempData["ErrorMessage"] = Truck.TruckNo + " Cannot be deleted it has already Entered the Termianl";
                    }
                    else
                    {
                     

                        Truck.DeleteReason = Model.DeleteReason;
                        Truck.IsDeleted = true;
                        Truck.DateDeleted = DateTime.UtcNow;
                        Truck.DeletedBy = myHelper.GetLoggedInuser();

                        await db.SaveChangesAsync();
                        TempData["Message"] = Truck.TruckNo + " deleted Successfully";

                    }
                   

                }
            }
            return View("index");
        }

        //Driver Controller
        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpGet]
        public IActionResult AddDriver(int Id)
        {
            if (Id > 0)
            {
                var Driver = db.Drivers.Where(i => i.DriverID == Id).FirstOrDefault();
                return PartialView("EditDriver", Driver);


            }
            else
            {
                return PartialView("AddDriver");
            }

        }
        
        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddDriver(int Id, Driver Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    if (db.Drivers.Any(i => i.LicenseNo.Equals(Model.LicenseNo.ToUpper())))
                    {
                        TempData["ErrorMessage"] = Model.LicenseNo + " already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.FirstName = Model.FirstName.ToUpper();
                        Model.LastName = Model.LastName.ToUpper();
                        Model.LicenseNo = Model.LicenseNo.ToUpper();
                        db.Drivers.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Driver with " + Model.LicenseNo + "  Added";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Driver = db.Drivers.Where(i => i.DriverID == Id).FirstOrDefault();
                   /* if (db.TruckEntries.Any(i => i.DriverID.Equals(Driver.DriverID)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Driver as already been assign to a truck Entry";
                    }
                    else
                    {*/
                        Driver.FirstName = Model.FirstName;
                        Driver.LastName = Model.LastName;
                        Driver.LicenseNo = Model.LicenseNo;
                        Driver.CountryID = Model.CountryID;
                        Driver.LicenseExpireDate = Model.LicenseExpireDate;

                        await db.SaveChangesAsync();
                        TempData["Message"] ="Driver with "+ Model.LicenseNo + " Edited Successfully";
                     // }
                }
            }
            return View("index");
        }
        
        [Authorize(Policy = "AddTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> EditDriver(Driver Model)
        {
            if (Model.DriverID == 0)
            {
                if (ModelState.IsValid)
                {
                    if (db.Drivers.Any(i => i.LicenseNo.Equals(Model.LicenseNo.ToUpper())))
                    {
                        TempData["ErrorMessage"] = Model.LicenseNo + " already exists";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.FirstName = Model.FirstName.ToUpper();
                        Model.LastName = Model.LastName.ToUpper();
                        Model.LicenseNo = Model.LicenseNo.ToUpper();
                        db.Drivers.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Driver with " + Model.LicenseNo + "  Added";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "Error Check your inputs again";
                }
            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Driver = db.Drivers.Where(i => i.DriverID == Model.DriverID).FirstOrDefault();
                   /* if (db.TruckEntries.Any(i => i.DriverID.Equals(Driver.DriverID)))
                    {
                        //ViewBag.Exist = Model.DepartName + "";
                        TempData["ErrorMessage"] = " Cannot Edit, Driver as already been assign to a truck Entry";
                    }
                    else
                    {*/
                        Driver.FirstName = Model.FirstName;
                        Driver.LastName = Model.LastName;
                        Driver.LicenseNo = Model.LicenseNo;
                        Driver.CountryID = Model.CountryID;
                        Driver.LicenseExpireDate = Model.LicenseExpireDate;

                        await db.SaveChangesAsync();
                        TempData["Message"] ="Driver with "+ Model.LicenseNo + " Edited Successfully";
                     // }
                }
            }
            return View("index");
        }

        [Authorize(Policy = "DeleteTruckRegistrationPolicy")]
        public IActionResult DeleteRegistedDriver(int Id)
        {
            return PartialView("DeleteRegisteredDriver");
           
        }

        [Authorize(Policy = "DeleteTruckRegistrationPolicy")]
        [HttpPost]
        public async Task<IActionResult> DeleteRegistedDriver(int Id, DeleteViewModel Model)
        {
            if (Id != 0)
            {

                if (ModelState.IsValid)
                {
                    var Driver = db.Drivers.Where(i => i.DriverID == Id).FirstOrDefault();
                   /* if (db.TruckEntries.Any(i => i.DriverID == Id))
                    {
                        TempData["ErrorMessage"] ="Driver with License No "+ Driver.LicenseNo + " Cannot be deleted it has already Entered the Termianl";
                    }
                    else
                    {*/
                        Driver.DeleteReason = Model.DeleteReason;
                        Driver.IsDeleted = true;
                        Driver.DateDeleted = DateTime.UtcNow;
                        Driver.DeletedBy = myHelper.GetLoggedInuser();

                        await db.SaveChangesAsync();
                        TempData["Message"] = Driver.LicenseNo + " deleted Successfully";

                    //}


                }
            }
            return View("index");
        }

        [Authorize(Policy = "AddTruckPolicy")]
        [HttpGet]
        public IActionResult EnterTerminalDriver(int Id)
        {
            ViewBag.TruckID = 0;
            if (Id > 0)
            {
                var Driver = db.Drivers.Where(i => i.DriverID == Id).FirstOrDefault();
                ViewBag.DriverID = Id;
               // return PartialView("AddTruckEntry",TruckEntry );
                return PartialView("~/Views/TruckEntry/AddTruckEntry.cshtml");


            }
            else
            {
                return PartialView("AddDriver");
            }

        }

        [Authorize(Policy = "AddTruckPolicy")]
        [HttpGet]
        public IActionResult EnterTerminalTruck(int Id)
        {
            ViewBag.DriverID = 0;
            if (Id > 0)
            {
                var Driver = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
                ViewBag.TruckID = Id;
                // return PartialView("AddTruckEntry",TruckEntry );
                return PartialView("~/Views/TruckEntry/AddTruckEntry.cshtml");


            }
            else
            {
                return PartialView("AddDriver");
            }

        }
        
        
          public async Task<IActionResult> AllTruckDriverRegistration(int truckPageIndex = 1, int driverPageIndex = 1, int pageSize = 20, string truckSearch = "", string driverSearch = "")
    {
        // Truck Registrations
        var truckQuery = db.TruckRegisters.Where(i=>i.IsDeleted==false).AsQueryable();

        if (!string.IsNullOrEmpty(truckSearch))
        {
            truckQuery = truckQuery.Where(r => r.TruckNo.Contains(truckSearch) || r.Country.CountryName.Contains(truckSearch) || r.CreatedBy.FirstName.Contains(truckSearch) || r.CreatedBy.LastName.Contains(truckSearch));
        }

        var truckItems = await truckQuery.Select(t => new TruckDriverRegistration
        {
            TruckID = t.TruckID,
            TruckNo = t.TruckNo,
            TruckCountryName = t.Country.CountryName,
            AxleType = t.AxleType,
            Colour = t.colour,
            IsAvailable = t.IsAvailable,
            TruckLocation = "", // Will be populated later
            TruckDateCreated = t.DateCreated,
            TruckCreatedBy = t.CreatedBy.FirstName + " " + t.CreatedBy.LastName
        }).ToListAsync();

        foreach (var item in truckItems)
        {
            var getTruckLocation = db.TruckEntries.Where(i => i.TruckID == item.TruckID && i.IsDeleted == false && i.status == false)
                .Include(i => i.Unit).FirstOrDefault();
            if (getTruckLocation != null)
            {
                item.TruckLocation = getTruckLocation.Unit.UnitName;
            }
        }

        var truckCount = truckItems.Count;
        var truckPaginatedItems = truckItems.Skip((truckPageIndex - 1) * pageSize).Take(pageSize).ToList();
        var truckModel = new ViewModels.PaginatedList<TruckDriverRegistration>(truckPaginatedItems, truckCount, truckPageIndex, pageSize);

        // Driver Registrations
        var driverQuery = db.Drivers.Where(i=>i.IsDeleted==false).AsQueryable();

        if (!string.IsNullOrEmpty(driverSearch))
        {
            driverQuery = driverQuery.Where(r => r.FirstName.Contains(driverSearch) || r.LastName.Contains(driverSearch) || r.LicenseNo.Contains(driverSearch) || r.Country.CountryName.Contains(driverSearch));
        }

        var driverItems = await driverQuery.Select(d => new TruckDriverRegistration
        {
            DriverID = d.DriverID,
            FirstName = d.FirstName,
            LastName = d.LastName,
            LicenseNo = d.LicenseNo,
            LicenseExpireDate = d.LicenseExpireDate,
            DriverCountryName = d.Country.CountryName,
            DriverDateCreated = d.DateCreated,
            DriverCreatedBy = d.CreatedBy.FirstName + " " + d.CreatedBy.LastName
        }).ToListAsync();

        var driverCount = driverItems.Count;
        var driverPaginatedItems = driverItems.Skip((driverPageIndex - 1) * pageSize).Take(pageSize).ToList();
        var driverModel = new ViewModels.PaginatedList<TruckDriverRegistration>(driverPaginatedItems, driverCount, driverPageIndex, pageSize);

        // Combine into a single view model
        var viewModel = new TruckDriverRegistrationViewModel
        {
            TruckRegistrations = truckModel,
            DriverRegistrations = driverModel,
            TruckSearch = truckSearch,
            DriverSearch = driverSearch,
            TruckPageIndex = truckPageIndex,
            DriverPageIndex = driverPageIndex,
            TruckTotalCount = truckCount,
            DriverTotalCount = driverCount
        };

        return View(viewModel);
    }

        public async Task<IActionResult> DownloadTruckExcel(string search = "")
        {
        var truckQuery = db.TruckRegisters.Where(i=>i.IsDeleted==false).AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            truckQuery = truckQuery.Where(r => r.TruckNo.Contains(search) || r.Country.CountryName.Contains(search) || r.CreatedBy.FirstName.Contains(search) || r.CreatedBy.LastName.Contains(search));
        }

        var truckItems = await truckQuery.Select(t => new TruckDriverRegistration
        {
            TruckID = t.TruckID,
            TruckNo = t.TruckNo,
            TruckCountryName = t.Country.CountryName,
            AxleType = t.AxleType,
            Colour = t.colour,
            IsAvailable = t.IsAvailable,
            TruckLocation = "", // Will be populated later
            TruckDateCreated = t.DateCreated,
            TruckCreatedBy = t.CreatedBy.FirstName + " " + t.CreatedBy.LastName
        }).ToListAsync();

        foreach (var item in truckItems)
        {
            var getTruckLocation = db.TruckEntries.Where(i => i.TruckID == item.TruckID && i.IsDeleted == false && i.status == false)
                .Include(i => i.Unit).FirstOrDefault();
            if (getTruckLocation != null)
            {
                item.TruckLocation = getTruckLocation.Unit.UnitName;
            }
        }

        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Truck Registrations");

            worksheet.Cells["A1"].Value = "Truck ID";
            worksheet.Cells["B1"].Value = "Truck No";
            worksheet.Cells["C1"].Value = "Country";
            worksheet.Cells["D1"].Value = "Axle Type";
            worksheet.Cells["E1"].Value = "Colour";
            worksheet.Cells["F1"].Value = "Availability";
            worksheet.Cells["G1"].Value = "Location";
            worksheet.Cells["H1"].Value = "Date Created";
            worksheet.Cells["I1"].Value = "Created By";

            int row = 2;
            foreach (var item in truckItems)
            {
                worksheet.Cells[$"A{row}"].Value = item.TruckID;
                worksheet.Cells[$"B{row}"].Value = item.TruckNo?.ToUpper();
                worksheet.Cells[$"C{row}"].Value = item.TruckCountryName?.ToUpper();
                worksheet.Cells[$"D{row}"].Value = item.AxleType;
                worksheet.Cells[$"E{row}"].Value = item.Colour?.ToUpper();
                worksheet.Cells[$"F{row}"].Value = item.IsAvailable ? "Not in terminal" : "Track in terminal";
                worksheet.Cells[$"G{row}"].Value = item.TruckLocation;
                worksheet.Cells[$"H{row}"].Value = item.TruckDateCreated.ToString("dd MMM, yyyy").ToUpper();
                worksheet.Cells[$"I{row}"].Value = item.TruckCreatedBy;

                row++;
            }

            worksheet.Cells.AutoFitColumns();

            byte[] fileContents = package.GetAsByteArray();
            string fileName = $"TruckRegistrations_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }

         public async Task<IActionResult> DownloadDriverExcel(string search = "")
    {
        var driverQuery = db.Drivers.Where(i=>i.IsDeleted==false).AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            driverQuery = driverQuery.Where(r => r.FirstName.Contains(search) || r.LastName.Contains(search) || r.LicenseNo.Contains(search) || r.Country.CountryName.Contains(search));
        }

        var driverItems = await driverQuery.Select(d => new TruckDriverRegistration
        {
            DriverID = d.DriverID,
            FirstName = d.FirstName,
            LastName = d.LastName,
            LicenseNo = d.LicenseNo,
            LicenseExpireDate = d.LicenseExpireDate,
            DriverCountryName = d.Country.CountryName,
            DriverDateCreated = d.DateCreated,
            DriverCreatedBy = d.CreatedBy.FirstName + " " + d.CreatedBy.LastName
        }).ToListAsync();

        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Driver Registrations");

            worksheet.Cells["A1"].Value = "Driver ID";
            worksheet.Cells["B1"].Value = "First Name";
            worksheet.Cells["C1"].Value = "Last Name";
            worksheet.Cells["D1"].Value = "License No";
            worksheet.Cells["E1"].Value = "License Expiring Date";
            worksheet.Cells["F1"].Value = "Nationality";
            worksheet.Cells["G1"].Value = "Date Created";
            worksheet.Cells["H1"].Value = "Created By";

            int row = 2;
            foreach (var item in driverItems)
            {
                worksheet.Cells[$"A{row}"].Value = item.DriverID;
                worksheet.Cells[$"B{row}"].Value = item.FirstName?.ToUpper();
                worksheet.Cells[$"C{row}"].Value = item.LastName?.ToUpper();
                worksheet.Cells[$"D{row}"].Value = item.LicenseNo?.ToUpper();
                worksheet.Cells[$"E{row}"].Value = item.LicenseExpireDate?.ToString("dd MMM, yyyy");
                worksheet.Cells[$"F{row}"].Value = item.DriverCountryName?.ToUpper();
                worksheet.Cells[$"G{row}"].Value = item.DriverDateCreated.ToString("dd MMM, yyyy").ToUpper();
                worksheet.Cells[$"H{row}"].Value = item.DriverCreatedBy;

                row++;
            }

            worksheet.Cells.AutoFitColumns();

            byte[] fileContents = package.GetAsByteArray();
            string fileName = $"DriverRegistrations_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
         
    public async Task<IActionResult> GetTruckData(int draw, int start = 0, int length = 10, string search = "")
    {
        var query = db.TruckRegisters
            .Where(t => !t.IsDeleted)
            .Include(t => t.Country)
            .Include(t => t.CreatedBy).AsQueryable();

        // Apply search filtering
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(t =>
                t.TruckNo.Contains(search) ||
                t.Country.CountryName.Contains(search) ||
                t.CreatedBy.FirstName.Contains(search) ||
                t.CreatedBy.LastName.Contains(search));
        }

        var recordsTotal = await db.TruckRegisters.CountAsync(); // Total unfiltered records
        var recordsFiltered = await query.CountAsync();         // Records after filtering

        var truckData = await query
            .OrderByDescending(t => t.DateCreated)
            .Skip(start)
            .Take(length)
            .Select(t => new
            {
                t.TruckID,
                truckNo = t.TruckNo.ToUpper(),
                countryName = t.Country.CountryName,
                t.AxleType,
                colour = t.colour,
                IsAvailableText = t.IsAvailable ? "Not in terminal" : "Truck in terminal",
                IsAvailableClass = t.IsAvailable ? "label label-success" : "label label-danger",
                Location = t.IsAvailable
                    ? null
                    : db.TruckEntries.Where(te => te.TruckID == t.TruckID && !te.IsDeleted && !te.status)
                        .Select(te => te.Unit.UnitName)
                        .FirstOrDefault(),
                DateCreated = t.DateCreated.ToString("dd MMM, yyyy"),
                CreatedByName = t.CreatedBy.FirstName.ToUpper() + " " + t.CreatedBy.LastName.ToUpper()
            }).ToListAsync();

        return Json(new
        {
            draw, // Pass the draw parameter received from DataTables
            recordsTotal,
            recordsFiltered,
            data = truckData
        });
    }


        
    public async Task<IActionResult> GetDriverData(int draw, int start = 0, int length = 10, string search = "")
    {
        var query = db.Drivers
            .Where(d => !d.IsDeleted)
            .Include(d => d.Country)
            .Include(d => d.CreatedBy).AsQueryable();

        // Apply search filtering
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(d =>
                d.FirstName.Contains(search) ||
                d.LastName.Contains(search) ||
                d.LicenseNo.Contains(search) ||
                d.Country.CountryName.Contains(search));
        }

        var recordsTotal = await db.Drivers.CountAsync(); // Total unfiltered records
        var recordsFiltered = await query.CountAsync();  // Records after filtering

        var driverData = await query
            .OrderByDescending(d => d.DateCreated)
            .Skip(start)
            .Take(length)
            .Select(d => new
            {
                d.DriverID,
                firstName = d.FirstName.ToUpper(),
                lastName = d.LastName.ToUpper(),
                licenseNo = d.LicenseNo.ToUpper(),
                LicenseExpireDate = d.LicenseExpireDate.ToString("dd MMM, yyyy"),
                countryName = d.Country.CountryName,
                DateCreated = d.DateCreated.ToString("dd MMM, yyyy"),
                CreatedByName = d.CreatedBy != null
                    ? d.CreatedBy.FirstName.ToUpper() + " " + d.CreatedBy.LastName.ToUpper()
                    : "N/A"
            }).ToListAsync();

        return Json(new
        {
            draw, // Pass the draw parameter received from DataTables
            recordsTotal,
            recordsFiltered,
            data = driverData
        });
    }



    }
}
