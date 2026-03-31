using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.Controllers
{
    [Authorize(Roles = "Admin, Logistics")]
    public class TmsTruckDriverRegistration : Controller
    {
        private readonly ITmsSettingsService _settingsService;
        private readonly TruckDbContext _context;
        private readonly DataHelper _dataHelper;
        private const int PageSize = 20; // Default page size

        public TmsTruckDriverRegistration(ITmsSettingsService settingsService,TruckDbContext context,DataHelper dataHelper)
        {
            _settingsService = settingsService;
            _context = context;
            _dataHelper = dataHelper;
        }
        #region Truck Management
        public async Task<IActionResult> Trucks(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            
            var trucksQuery = _settingsService.GetAllTrucksQueryable();
            
            if (!string.IsNullOrEmpty(searchString))
            {
                trucksQuery = trucksQuery.Where(t => 
                    t.TruckNo.Contains(searchString) ||
                    t.Country.CountryName.Contains(searchString) ||
                    t.colour.Contains(searchString) );
            }
            
            var paginatedList = await PaginatedList<TmsTruckRegister>.CreateAsync(
                trucksQuery.AsNoTracking(), 
                pageNumber ?? 1, 
                PageSize);
                
            return View(paginatedList);
        }
        
        [Authorize(Policy = "AddTMSTruckDriverPolicy")]
        public async Task<IActionResult> CreateTruck()
        {
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).OrderBy(i=>i.CountryName).ToListAsync();  
            return View();
        }

        [Authorize(Policy = "AddTMSTruckDriverPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTruck(TmsTruckRegister truckRegister)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _settingsService.CreateTruckAsync(truckRegister);
                    TempData["SuccessMessage"] = "Truck created successfully!";
                    return RedirectToAction(nameof(Trucks));
                }
                catch (Exception ex)
                {
                    // Log the error
                    TempData["ErrorMessage"] = ex.Message;
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
            }

            // Reload countries if we need to return the view
            ViewBag.Countries = await _context.Country
                .Where(i => !i.IsDeleted)
                .OrderBy(c => c.CountryName)
                .ToListAsync();
        
            return View(truckRegister);
        }

        [Authorize(Policy = "EditTMSTruckDriverPolicy")]
        public async Task<IActionResult> EditTruck(Guid id)
        {
            var truck = await _settingsService.GetTruckByIdAsync(id);
            if (truck == null)
            {
                TempData["ErrorMessage"] = "Truck not found";
                return RedirectToAction(nameof(Trucks));
            }


            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();;
            return View(truck);
        }

        [Authorize(Policy = "EditTMSTruckDriverPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTruck(TmsTruckRegister truckRegister)
        {
            if (ModelState.IsValid)
            {  
                try
                {
                    await _settingsService.UpdateTruckAsync(truckRegister);
                    TempData["SuccessMessage"] = "Truck updated successfully!";
                    return RedirectToAction(nameof(Trucks));
                }
                catch (Exception ex)
                {
                    // Log the error
                    TempData["ErrorMessage"] = "An error occurred while updating the truck. Please try again.";
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
            }
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();
            return View(truckRegister);
        }
        
        // GET: DeleteTruck
        [Authorize(Policy = "DeleteTMSTruckDriverPolicy")]
        public async Task<IActionResult> DeleteTruck(Guid id)
        {
            var truck = await _settingsService.GetTruckByIdAsync(id);
            if (truck == null)
            {
                TempData["ErrorMessage"] = "Truck not found";
                return RedirectToAction(nameof(Trucks));
            }
            return View(truck);
        }

        [HttpPost]
        [Authorize(Policy = "DeleteTMSTruckDriverPolicy")]
        public async Task<IActionResult> DeleteTruck(Guid id,string reason)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(reason))
                {
                    TempData["ErrorMessage"] = "Please provide a reason for deletion";
                    return RedirectToAction(nameof(EditTruck), new { id });
                }

                await _settingsService.DeleteTruckAsync(id, reason);
                TempData["SuccessMessage"] = "Truck deleted successfully!";
                return RedirectToAction(nameof(Trucks));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the truck: " + ex.Message;
                return RedirectToAction(nameof(EditTruck), new { id });
            }
        }

        #endregion
        
        #region Driver Management
        
        public async Task<IActionResult> Drivers(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
    
            var driversQuery = _settingsService.GetAllDriversQueryable();
    
            if (!string.IsNullOrEmpty(searchString))
            {
                driversQuery = driversQuery.Where(d => 
                    d.FirstName.Contains(searchString) ||
                    d.LastName.Contains(searchString) ||
                    d.LicenseNo.Contains(searchString) ||
                    (d.Country != null && d.Country.CountryName.Contains(searchString)));
            }
    
            var paginatedList = await PaginatedList<TmsDriverRegistration>.CreateAsync(
                driversQuery.AsNoTracking(), 
                pageNumber ?? 1, 
                PageSize);
        
            return View(paginatedList);
        }

        [Authorize(Policy = "AddTMSTruckDriverPolicy")]
        public async Task<IActionResult> CreateDriver()
        {
            ViewBag.Countries = await _context.Country
                .Where(i => !i.IsDeleted)
                .OrderBy(c => c.CountryName)
                .ToListAsync();  
            return View();
        }

        [Authorize(Policy = "AddTMSTruckDriverPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDriver(TmsDriverRegistration driver)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _settingsService.CreateDriverAsync(driver);
                    TempData["SuccessMessage"] = "Driver created successfully!";
                    return RedirectToAction(nameof(Drivers));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
            }
    
            ViewBag.Countries = await _context.Country
                .Where(i => !i.IsDeleted)
                .OrderBy(c => c.CountryName)
                .ToListAsync();  
            return View(driver);
        }
        
        [Authorize(Policy = "EditTMSTruckDriverPolicy")]
        public async Task<IActionResult> EditDriver(Guid id)
        {
            var driver = await _settingsService.GetDriverByIdAsync(id);
            if (driver == null)
            {
                TempData["ErrorMessage"] = "Driver not found";
                return RedirectToAction(nameof(Drivers));
            }

            ViewBag.Countries = await _context.Country
                .Where(i => !i.IsDeleted)
                .OrderBy(c => c.CountryName)
                .ToListAsync();  
            return View(driver);
        }

        [Authorize(Policy = "EditTMSTruckDriverPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDriver(TmsDriverRegistration driver)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _settingsService.UpdateDriverAsync(driver);
                    TempData["SuccessMessage"] = "Driver updated successfully!";
                    return RedirectToAction(nameof(Drivers));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "An error occurred while updating the driver. Please try again.";
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
            }
    
            ViewBag.Countries = await _context.Country
                .Where(i => !i.IsDeleted)
                .OrderBy(c => c.CountryName)
                .ToListAsync();  
            return View(driver);
        }
        
        // GET: DeleteDriver
        [Authorize(Policy = "DeleteTMSTruckDriverPolicy")]
        public async Task<IActionResult> DeleteDriver(Guid id)
        {
            var driver = await _settingsService.GetDriverByIdAsync(id);
            if (driver == null)
            {
                TempData["ErrorMessage"] = "Driver not found";
                return RedirectToAction(nameof(Drivers));
            }
            return View(driver);
        }
        
        [Authorize(Policy = "DeleteTMSTruckDriverPolicy")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDriver(Guid id, string reason)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(reason))
                {
                    TempData["ErrorMessage"] = "Please provide a reason for deletion";
                    return RedirectToAction(nameof(EditDriver), new { id });
                }

                await _settingsService.DeleteDriverAsync(id, reason);
                TempData["SuccessMessage"] = "Driver deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the driver: " + ex.Message;
            }
    
            return RedirectToAction(nameof(Drivers));
        }


        #endregion

        
        // GET
        // GET
        public IActionResult Index()
        {
            return View();
        }
    }
}