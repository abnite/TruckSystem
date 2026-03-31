using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class TransferController : Controller
    {
        private readonly TruckDbContext db;
        private readonly ConbisproContext CDb;
        private readonly DataHelper myHelper;

        public TransferController(TruckDbContext db, ConbisproContext CDb, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
            this.CDb = CDb;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            ViewBag.TruckEntryID = 0;
            return View();
        }

        [HttpPost]
        public IActionResult SearchTruck(SearchTruckViewModel model )
        {
            var getTruckEntry = db.TruckEntries.Where(i => i.TruckRegister.TruckNo == model.TruckNo && (i.DateArrival).Date == model.EntryDate.Date).FirstOrDefault();

            if (getTruckEntry != null)
            {
                ViewBag.TruckEntryID = getTruckEntry.TruckEntryId;
            }
            else
            {
                TempData["ErrorMessage"] = "Wrong Input";
                ViewBag.TruckEntryID = 0;
            }
           

            return View("Index");
        }

        public IActionResult AddTraTransferContainer(int ID)
        {
            var getAssignmentDetails = db.ContainerAssignments.Where(i => i.AssignmentID == ID).FirstOrDefault();
            ViewBag.EntryID = getAssignmentDetails.TruckEntryId;
            ViewBag.ContainerID = getAssignmentDetails.ContainerID;
          
            return PartialView("AddTransfer");
        }

        [HttpPost]
        public async Task<IActionResult> TransferContainer(TransferViewModel model)
        {
            ViewBag.TruckEntryID = model.TruckEntryId;
            var getAssignment =await db.ContainerAssignments.Where(i => i.TruckEntryId == model.TruckEntryId).FirstOrDefaultAsync();
            Transfer transfer = new Transfer();

            transfer.FromTruckEntryId = model.TruckEntryId;
            transfer.ToTruckEntryId = model.TransferTOEntryID;
            transfer.DateTransferred = model.DateTransfered;
            transfer.Reason = model.Reason;
            model.Status = model.Status;

            getAssignment.Trasnsferstatus = "TransferFrom";
           // if(getAssignment.)
            getAssignment.IsDeleted = true;
            getAssignment.DeletedBy = myHelper.GetLoggedInuser();
            getAssignment.DateDeleted = DateTime.UtcNow;


            ContainerAssignment containerAssignment = new ContainerAssignment();
            containerAssignment.Trasnsferstatus = "TransferTo";
            containerAssignment.TruckEntryId = model.TransferTOEntryID;
            containerAssignment.ContainerID = model.ContinerID;
            containerAssignment.ContainerLoadingSatus = model.Status;
            containerAssignment.CreatedBy = myHelper.GetLoggedInuser();
            containerAssignment.DateLoaded = model.DateTransfered;
            containerAssignment.containerNo = model.ContainerNo;
            containerAssignment.ContainerSize = getAssignment.ContainerSize;

            db.Transfers.Add(transfer);
            db.ContainerAssignments.Add(containerAssignment);

            await db.SaveChangesAsync();
            TempData["Message"] = "Transfer completed Successfully";
            //model.

            return View("Index");
        }
    }

}
