using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize]
    public class HistoryController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public HistoryController(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            ViewBag.Truck = 0;
            return View();
        }
        public IActionResult SearchTruck(SearchTruckViewModel model)
        {
            
                    ViewBag.Truck = model.TruckID;
            return View("Index");
        }

        public IActionResult ViewContainerHistory(int Id)
        {

            ViewBag.Truck = Id;
            return View("ViewContainers");
        }
        [HttpGet]
        public IActionResult WayBillNoSearch()
        {         
            
                return PartialView("_wayBill");       

        }

        public IActionResult WayBillNoSearch(WaybillVieModel model)
        {
            var getWayBillcount = db.ExitTrucks.Where(i => i.WayBillNo == model.WayBillNoCheck).Count();
            if(getWayBillcount>0)
            {
                ViewBag.WayBillNo = model.WayBillNoCheck;
                TempData["Message"] = "Waybill Number found";
                return View("WayBillResult");

            }
            else
            {
                TempData["ErrorMessage"] = "Waybill Number doesnot Exit";
                return View("~/Views/Dashboard/index.cshtml");
            }
           
        }


    }
}
