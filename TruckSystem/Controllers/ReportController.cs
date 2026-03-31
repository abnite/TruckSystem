using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.ApplicationClass;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly TruckDbContext db;
        private readonly ConbisproContext CDb;
        private readonly DataHelper myHelper;

        public ReportController(TruckDbContext db, ConbisproContext CDb, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
            this.CDb = CDb;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult ContainerSearch(ReportSearch model)
        {

        
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("Index");
        }

        public IActionResult TruckEntry()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult UnarrivedTruck()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult ExitedWithoutPayment()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult HalfLoadedTruck()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult AllExitedTrucks()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }
        public IActionResult TruckSearch(ReportSearch model)
        {
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("TruckEntry");
        }
        public IActionResult GetAllAssignedContainers(ReportSearch model)
        {
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("AllAssignedContainers");
        }
        [HttpPost]
        public IActionResult HalfLoadedTruck(ReportSearch model)
        {
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("HalfLoadedTruck");
        }
        [HttpPost]
        public IActionResult AllExitedTrucks(ReportSearch model)
        {
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("AllExitedTrucks");
        }

        [HttpPost]
        public IActionResult SearchUnarrivedTruck(ReportSearch model)
        {
            ViewBag.StartDate = model.startDate.ToString();
            ViewBag.EndDate = model.EndDate.ToString();
            return View("UnarrivedTruck");
        }


        public IActionResult Transfer()
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            return View();
        }

        [HttpPost]
        public IActionResult Transfer(ReportSearch model)
        {

            return View("Transfer");
        }

        public IActionResult UpdateInterchange(int Id)
        {
            ViewBag.TruckEntryID = Id;
            return PartialView("UpdateTruckInterchange");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateInterchange(TruckInterchange model)
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            var getTruckInfor =
                await db.ExitTrucks.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefaultAsync();
            if (model.InterchangeNo == "")
            {
                TempData["MessageError"] = " Interchange No cannot be Empty";
            }
            else
            {
                getTruckInfor.InterchangeNo = model.InterchangeNo.Replace(" ","");
                await db.SaveChangesAsync(); 
                TempData["Message"] = " Interchange Update Successfully";
            }
            return View("UnarrivedTruck");
        }

        public async Task<IActionResult> UpdateArrivalTruck(int Id)
        {
            ViewBag.StartDate = "";
            ViewBag.EndDate = "";
            var getTruckEntry=  await db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefaultAsync();

          getTruckEntry.Arrive = "Yes";
          await db.SaveChangesAsync();
          TempData["Message"] = " Track Cleared Successfully";
            return View("UnarrivedTruck");
        }

        public IActionResult Waiver()
        {
            return View();
        }
        
        public async Task<IActionResult> ViewWaivedReason(int Id)
        {
            var getReason = await db.Waivers.Where(i => i.WaiverID == Id).Select(i=>i.Reason).FirstOrDefaultAsync();
            ViewBag.Reason = getReason;
            return PartialView("_ViewWaiverReason");
        }
        
        public async Task<IActionResult> UnArrivedTransferNotes(UnarrivedTruckSearchVM searchModel)
        {
            // Base query for unarrived trucks
            var query = db.TransferNotes
                .Include(t => t.TruckEntry)
                .Include(t => t.TruckEntry.TruckRegister)
                .Where(t => !t.arrivalStatus && !t.IsDeleted.Value);
    
            // Apply filters
            if (!string.IsNullOrEmpty(searchModel.TruckNumber))
            {
                query = query.Where(t => t.TruckEntry.TruckRegister.TruckNo.Contains(searchModel.TruckNumber));
            }
    
            if (searchModel.FromDate.HasValue)
            {
                query = query.Where(t => t.DateAdded >= searchModel.FromDate.Value);
            }
    
            if (searchModel.ToDate.HasValue)
            {
                query = query.Where(t => t.DateAdded <= searchModel.ToDate.Value.AddDays(1));
            }
    
            // Order and paginate
            query = query.OrderByDescending(t => t.DateAdded);
    
            var result = await ApplicationClass.PaginatedList<TransferNote>.CreateAsync(query, searchModel.PageNumber, searchModel.PageSize);
    
            ViewBag.SearchModel = searchModel;
            return View(result);
        }
    }
}
