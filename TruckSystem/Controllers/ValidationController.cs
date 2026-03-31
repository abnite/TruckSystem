using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Conbis;
using TruckSystem.Data;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    public class ValidationController : Controller
    {
        // GET: /<controller>/
        private readonly TruckDbContext db;
        private readonly ConbisproContext CDb;
        private readonly DataHelper myHelper;

        public ValidationController(TruckDbContext db, DataHelper myHelper, ConbisproContext CDb)
        {

            this.db = db;
            this.myHelper = myHelper;
            this.CDb = CDb;
        }
     

        [AcceptVerbs("Get", "Post")]
        public IActionResult ValidateGetWayBillNo(string WayBillNo )
        {
            var GetWayBillNo = db.ExitTrucks.Where(i => i.WayBillNo == WayBillNo).Count();
            if (GetWayBillNo > 0)
            {
                return Json("Invalid Waybill number");
            }
            return Json(true);
        }
        [AcceptVerbs("Get", "Post")]
      /*  public IActionResult ValidateLicense(int DriverID)
        {
            var GetDriver = db.Drivers.Where(i => i.DriverID == DriverID).FirstOrDefault();
            DateTime DriverLicense = GetDriver.LicenseExpireDate;
            DateTime Now = DateTime.UtcNow;
            if ( DriverLicense < Now)
            {
                return Json("License Expired");
            }
           // else
           // return Json(true);
            var TruckDriverCount = db.TruckEntries.Where(i => (i.DriverID == DriverID) && (i.status == false)&&i.IsDeleted==false).Count();
            if (TruckDriverCount > 0)
            {
                return Json("Driver Already Assign to a Truck in the Terminal");
            }
            else
                return Json(true);
        }
        [AcceptVerbs("Get", "Post")]
        public IActionResult CheckTruckAvailability(int TruckID)
        {
            var TruckCount = db.TruckEntries.Where(i => (i.TruckID == TruckID) && (i.status == false) && i.IsDeleted==false).Count();
            
            if (TruckCount>0)
            {
                return Json("Truck already in the Terminal");
            }
            else
                return Json(true);
        }*/
        [AcceptVerbs("Get", "Post")]
       /* public IActionResult CheckDriverAvailability(int DriverID)
        {
           var TruckDriverCount = db.TruckEntries.Where(i => (i.DriverID == DriverID) && (i.status == false)).Count();
            if (TruckDriverCount > 0)
            {
                return Json("Driver Already Assign to a Truck in the Terminal");
            }
            else
                return Json(true);
        }*/
        public IActionResult CheckWayBillAvailability(string WayBillNoCheck)
        {
            var WaybillCount = db.ExitTrucks.Where(i => (i.WayBillNo == WayBillNoCheck)).Count();
            if (WaybillCount == 0)
            {
                return Json("WayBill Does Not Exist");
            }
            else
                return Json(true);
        }
       
      [AcceptVerbs("Get", "Post")]
        public IActionResult CheckInvoice(string Id, string InvoiceNo, int DaysPaid)
        {
           // var getTruckEntry=bv
            if(DaysPaid > 0)
            {
                var checkInvoice = CDb.TmsInvoices.Where(i => i.InvoiceNumber == InvoiceNo).FirstOrDefault();
                if (checkInvoice == null)
                {
                    return Json("Invoice doesnot exist");
                }
                else if (checkInvoice != null)
                {
                    if (checkInvoice.PaymentStatus != 1)
                    {
                        return Json("Invoice not Paid");
                    }
                    else
                    {
                    /*    var getotherInvoices = db.WaitingAreas.Where(i => i.InvoiceNo == InvoiceNo).Count();
                        if (getotherInvoices > 0)
                        {
                            return Json("Invoice Already assigned to a Truck");
                        }
                        else
                            return Json(true);*/
                    }


                }
            }
            else
            {
                return Json(true);
            }
            return Json(true);
            
        }

        [AcceptVerbs("Get", "Post")]
        public IActionResult ActionResult(string InvoiceNo, int DaysPaid)
        {
            return Json(true);
        }

        [AcceptVerbs("Get","Post")]
        public IActionResult CheckDayspaid(int DaysPaid, int PayableDays)
        {
            if(PayableDays==DaysPaid)
            {
                return Json(true);
            }
            else
            {
                return Json("Days Paid Cant be greater or less than than Payable Days");
            }
            
        }

        [AcceptVerbs("Get", "Post")]
        public IActionResult CheckArrivalDate(DateTime DateArrival)
        {
            DateTime dateNow = DateTime.UtcNow;
            if (DateArrival > dateNow)
            {
                return Json("Truck Arrival Date Cannot be Greater Than Today");
            }
            else
            {
                return Json(true);
            }

        }


    }
}
