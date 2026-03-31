using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Interfaces;
using TruckSystem.Models;

namespace TruckSystem.Controllers
{
    public class TmsSettingsController : Controller
    { 
        private readonly ITmsSettingsService _settingsService;
        private readonly TruckDbContext _context;
        private readonly DataHelper _dataHelper;
        private const int PageSize = 20; // Default page size

        public TmsSettingsController(ITmsSettingsService settingsService,TruckDbContext context)
        {
            _settingsService = settingsService;
            _context = context;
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

        public async Task<IActionResult> CreateTruck()
        {
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();  
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTruck(TmsTruckRegister truckRegister)
        {
            if (ModelState.IsValid)
            {
                await _settingsService.CreateTruckAsync(truckRegister);
                TempData["SuccessMessage"] = "Truck Created Successfully";
                return RedirectToAction(nameof(Trucks));
            }
            else
            {
                TempData["ErrorMessage"] = "Error Check your inputs again";
            }
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();;
            return View(truckRegister);
        }

        public async Task<IActionResult> EditTruck(Guid id)
        {
            var truck = await _settingsService.GetTruckByIdAsync(id);
            if (truck == null) return NotFound();

            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();;
            return View(truck);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTruck(TmsTruckRegister truckRegister)
        {
            if (ModelState.IsValid)
            {
                await _settingsService.UpdateTruckAsync(truckRegister);
                TempData["SuccessMessage"] = "Truck Updated Successfully";
                return RedirectToAction(nameof(Trucks));
            }
            else
            {
                TempData["ErrorMessage"] = "Error Check your inputs again";
            }
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();
            return View(truckRegister);
        }
        
        // GET: DeleteTruck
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

        public async Task<IActionResult> DeleteTruck(Guid id,string reason)
        {
            await _settingsService.DeleteTruckAsync(id, reason);
            TempData["SuccessMessage"] = "Truck Deleted Successfully";
            return RedirectToAction(nameof(Trucks));
        }

        #endregion
        
        #region Driver Management

        public async Task<IActionResult> Drivers()
        {
            var drivers = await _settingsService.GetAllDriversAsync();
            return View(drivers);
        }

        public async Task<IActionResult> CreateDriver()
        {
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();  
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDriver(TmsDriverRegistration driver)
        {
            if (ModelState.IsValid)
            {
                await _settingsService.CreateDriverAsync(driver);
                TempData["SuccessMessage"] = "Driver Created Successfully";
                return RedirectToAction(nameof(Drivers));
            }
            else
            {
                TempData["ErrorMessage"] = "Error Check your inputs again";
            }
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();  
            return View(driver);
        }

        public async Task<IActionResult> EditDriver(Guid id)
        {
            var driver = await _settingsService.GetDriverByIdAsync(id);
            if (driver == null) return NotFound();

            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();  
            return View(driver);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDriver(TmsDriverRegistration driver)
        {
            if (ModelState.IsValid)
            {
                await _settingsService.UpdateDriverAsync(driver);
                TempData["SuccessMessage"] = "Driver Updated Successfully";
                return RedirectToAction(nameof(Drivers));
            }
            else
            {
                TempData["ErrorMessage"] = "Error Check your inputs again";
            }
            ViewBag.Countries = await _context.Country.Where(i => i.IsDeleted == false).ToListAsync();  
            return View(driver);
        }

        public async Task<IActionResult> DeleteDriver(Guid id, string reason)
        {
            await _settingsService.DeleteDriverAsync(id, reason);
            TempData["SuccessMessage"] = "Driver Deleted Successfully";
            return RedirectToAction(nameof(Drivers));
        }

        #endregion

        
        // GET
        public IActionResult Index()
        {
            return RedirectToAction("Trucks");
        }
    }
}