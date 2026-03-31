using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    public class PaymentController : Controller
    {
        // GET: /<controller>/
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public PaymentController(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }
        public IActionResult Index()
        {
            ViewBag.Truck = 0;
            return View();
        }

        public IActionResult SearchTruck(PaymentViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var GetTruckCount = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).Count();
            if (GetTruckCount > 0)
            {
                var GetTruckinfo = db.TruckRegisters.Where(i => i.TruckNo == model.TruckNo && i.IsDeleted == false).FirstOrDefault();
                var TruckCount = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Count();
                var GetTruckId = db.TruckEntries.Where(i => i.TruckID == GetTruckinfo.TruckID && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).FirstOrDefault();


                if (TruckCount > 0)
                {
                    var getPaymentcount = db.PaymentDetails.Where(i => i.TruckEntryId == GetTruckId.TruckEntryId).Count();
                    if (getPaymentcount>0)
                    {
                        var getPaymentDays = db.PaymentDetails.Where(i => i.TruckEntryId == GetTruckId.TruckEntryId).Sum(i => i.Paiddays);
                        DateTime StartDate = GetTruckId.DateArrival;

                        DateTime EndDate = DateTime.UtcNow;

                       double days = 1 + (EndDate - StartDate).Days;

                        TimeSpan ts = new TimeSpan(1, 0, 0, 0);
                        TimeSpan dt3 = (EndDate - StartDate) + ts;
                       int countDays = 0;

                        for (int i = 1; i < dt3.Days + 1; i++)
                        {
                            EndDate = EndDate.Add(ts);
                            if (EndDate.DayOfWeek != DayOfWeek.Sunday)
                            {
                                countDays++;
                            }
                        }
                        double finaldays = countDays - 3;
                        if(finaldays==getPaymentDays)
                        {
                            ViewBag.Truck = 0;
                            TempData["ErrorMessage"] = model.TruckNo + " Days Paid in full";
                            
                        }
                        else
                        {
                            ViewBag.Truck = GetTruckId.TruckEntryId;
                        }

                    }
                    else { 
                    ViewBag.Truck = GetTruckId.TruckEntryId;
                  
                    }
                    return View("index");

                }
                else
                {
                    ViewBag.Truck = 0;
                    TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                     return View("index");
                }
            }
            else
            {
                ViewBag.Truck = 0;
                TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                return View("index");
            }

        }


        [HttpPost]
        public async Task<IActionResult> TruckExit(int Id, PaymentViewModel Model)
        {
            var GetTruckId = db.TruckEntries.Where(i => i.TruckEntryId == Model.TruckEntryID).FirstOrDefault();
            var GetContainerId = db.ContainerAssignments.Where(i => i.TruckEntryId == Model.TruckEntryID).ToList();
            var getAssignCont = db.ContainerAssignments.Where(i => i.TruckEntryId == Model.TruckEntryID && i.TruckEntry.status == false).Count();
            foreach (var ConId in GetContainerId)
            {
                var GetContainerInfo = db.ContainerDetails.Where(i => i.ContainerID == ConId.ContainerID).FirstOrDefault();
               // GetContainerInfo.status = true;
            }
            Model.CreatedBy = myHelper.GetLoggedInuser();
            //if (getAssignCont > 0)
            //{

            //    Model.WayBillNo = Model.WayBillNo.ToUpper();
            //}
            //else
            //{
            //    Model.WayBillNo = "";
            //}
            //GetTruckId.status = true;
            //// Model.UnitID = myHelper.getUserLocation();
            //db.ExitTrucks.Add(Model);

            await db.SaveChangesAsync();
            ViewBag.Truck = 0;
            return View("index");
        }

        public async Task<IActionResult> Pay(int Id,PaymentDetail model,PaymentViewModel model2)
        {
            model.CreatedBy = myHelper.GetLoggedInuser();
            model.PaymentAmount = model2.paymentAmount;
            model.TruckEntryId = model2.TruckEntryID;
            model.Paiddays = model2.paidDays;
            model.ChargeID = model2.rateID;
            model.status = true;
                
            db.PaymentDetails.Add(model);
            await db.SaveChangesAsync();
            TempData["Message"] = model2.TruckNo + " payment completed";
            ViewBag.Truck = 0;
            return View("Index");
        }
    }
}
