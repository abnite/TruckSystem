using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using TruckSystem.ApplicationClass;
using TruckSystem.Conbis;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize]
    public class TruckEntryController : Controller
    {
        private readonly TruckDbContext db;
        private readonly ConbisproContext CDb;
        private readonly DataHelper myHelper;

        public TruckEntryController(TruckDbContext db, ConbisproContext CDb, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
            this.CDb = CDb;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Policy = "AddTruckPolicy")]
        public IActionResult AddTruck(int Id)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckID = 0;
            if (Id == 0)
            {
                TruckEntry NewTruck = new TruckEntry();
                return PartialView("AddTruckEntry", NewTruck);

            }
            else
            {
                var Truck = db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefault();
                return PartialView("EditTruck", Truck);
            }
            // return View();
        }
        
        [Authorize(Policy = "AddTruckPolicy")]
        public IActionResult ChangeDriver(int Id)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckID = 0;
            if (Id == 0)
            {
                TruckEntry NewTruck = new TruckEntry();
                return PartialView("AddTruckEntry", NewTruck);

            }
            else
            {
                var Truck = db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefault();
                ViewBag.DriverID = Truck.DriverID;
                ViewBag.TruckID = Truck.TruckID;
                return PartialView("ChangeTruckDriver", Truck);
            }
            // return View();
        }



        public JsonResult GetDays(DateTime dateTime, int TruckEntryID)
        {
            var getTruck = db.WaitingAreas.Where(i => i.TruckEntryId == TruckEntryID && i.ExitDate == null).Include(i => i.TruckEntry).Include(i => i.TruckEntry.Unit).FirstOrDefault();


            int waiverDays = 0;
            var getwaiver = db.Waivers.Where(i => i.WaitingID == getTruck.WaitingID && i.IsDeleted == false).FirstOrDefault();
            if (getwaiver != null)
            {
                waiverDays = getwaiver.WaivedDays;
            }

            int countDays = 0;
            var countTruckWaitingntry = db.WaitingAreas.Where(i => i.TruckEntryId == TruckEntryID && i.ExitDate != null).ToList();
            foreach (var c in countTruckWaitingntry)
            {
                countDays += c.DaysSpent;
            }

            int getfreeDays = getTruck.TruckEntry.Unit.UnitFreeDays;
            DateTime StartDate = getTruck.EntryDate.Date;
            DateTime EndDate = Convert.ToDateTime(dateTime).Date;


            double days = 1 + ((EndDate - StartDate).Days);
            double payableDays = 0;

            if (countDays >= getfreeDays)
            {
                getfreeDays = 0;
            }
            ////////////////////////////////////////////

            TimeSpan ts = new TimeSpan(1, 0, 0, 0);
            TimeSpan dt3 = (EndDate - StartDate) + ts;
            int countAllDays = 0;

            for (int i = 1; i <= dt3.Days; i++)
            {
                StartDate = StartDate.Add(ts);
                if (StartDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    countAllDays++;
                }
            }

            ////////////////////////////////////////////

            // payableDays = days - getfreeDays;

            payableDays = countAllDays - getfreeDays;


            if (payableDays <= 0)
            {
                payableDays = 0;
            }


            return Json(new { Days=days, Payable=payableDays }) ;
        }




        [Authorize(Policy = "AddTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddTruck(int Id, TruckEntry Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    var TruckCount = db.TruckEntries.Where(i => (i.TruckID == Model.TruckID) && (i.status == false)&& i.IsDeleted==false).Count();
                   
                    if (TruckCount > 0)
                    {
                        TempData["ErrorMessage"] =  "Sorry cannot Add Truck Entry. Truck is still in the Terminal";
                    }
                    else
                    {
                        var location = myHelper.getUserLocation();
                        var TruckDriverCount = db.TruckEntries.Where(i => i.DriverID==Model.DriverID && i.status == false && i.IsDeleted==false).Count();
                        var selectDefaultDriver = db.Drivers.Where(i => i.FirstName == "N/A").FirstOrDefault();
                        var getTruckRegisted = db.TruckRegisters.Where(i => i.TruckID == Model.TruckID).FirstOrDefault();
                        var UserLoacation = db.Units.Where(i => i.UnitID == location).FirstOrDefault();
                        if(TruckDriverCount>0)
                        {
                            TempData["ErrorMessage"] = "Sorry cannot Add Truck Entry. The Driver has already been assign to a Truck in the Terminal";
                        }
                        else
                        {
                            Model.CreatedBy = myHelper.GetLoggedInuser();
                            if (Model.DriverID == 0)
                            {
                                Model.DriverID = selectDefaultDriver.DriverID;
                            }
                            if(UserLoacation.EntryType=="Last Entry")
                            {
                                var CheckInterchange = db.ExitTrucks.Where(i => i.InterchangeNo == Model.InterchangeNo).FirstOrDefault();
                                if(CheckInterchange==null)
                                {
                                }
                                else
                                {
                                    var getInfo = db.TruckEntries.Where(i => i.TruckEntryId == CheckInterchange.TruckEntryId).FirstOrDefault();
                                    getInfo.Arrive = "Yes";
                                }
                                
                                Model.InterchangeNo = Model.InterchangeNo;
                                
                            }
                            getTruckRegisted.IsAvailable = false;
                            Model.UnitID = myHelper.getUserLocation();
                            db.TruckEntries.Add(Model);
                            await db.SaveChangesAsync();

                            if (UserLoacation.EntryType == "Last Entry")
                            {
                                Model.InterchangeNo = Model.InterchangeNo;
                                var getTruck = db.TruckEntries.Where(i => i.TruckID == Model.TruckID && i.status == false).FirstOrDefault();
                                WaitingArea waitingArea = new WaitingArea();
                                waitingArea.TruckEntryId = getTruck.TruckEntryId;
                                waitingArea.EntryDate = getTruck.DateArrival;
                                waitingArea.CreatedBy = myHelper.GetLoggedInuser();
                                db.WaitingAreas.Add(waitingArea);
                                await db.SaveChangesAsync();
                            }

                            TempData["Message"] = "Truck Added successfully";

                           

                        }
                      
                    }
                    return View("Index");
                }


            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Truck = db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefault();
                    var CountTruck = db.TruckEntries.Where(i => i.TruckEntryId == Id && i.status == false && i.IsDeleted == false).Count();
                    if (CountTruck > 0)
                    {
                        Truck.TruckID = Model.TruckID;
                        Truck.DriverID = Model.DriverID;
                        
                        Truck.DateArrival = Model.DateArrival;
                        await db.SaveChangesAsync();
                        TempData["Message"] = " truck Edited Successfully";
                    }
                }
            }
            return View("Index");


        }
        
            [Authorize(Policy = "AddTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> ChangeDriver(int Id, TruckEntry Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    var TruckCount = db.TruckEntries.Where(i => (i.TruckID == Model.TruckID) && (i.status == false)&& i.IsDeleted==false).Count();
                   
                    if (TruckCount > 0)
                    {
                        TempData["ErrorMessage"] =  "Sorry cannot Add Truck Entry. Truck is still in the Terminal";
                    }
                    else
                    {
                        var location = myHelper.getUserLocation();
                        var TruckDriverCount = db.TruckEntries.Where(i => i.DriverID==Model.DriverID && i.status == false && i.IsDeleted==false).Count();
                        var selectDefaultDriver = db.Drivers.Where(i => i.FirstName == "N/A").FirstOrDefault();
                        var getTruckRegisted = db.TruckRegisters.Where(i => i.TruckID == Model.TruckID).FirstOrDefault();
                        var UserLoacation = db.Units.Where(i => i.UnitID == location).FirstOrDefault();
                        if(TruckDriverCount>0)
                        {
                            TempData["ErrorMessage"] = "Sorry cannot Add Truck Entry. The Driver has already been assign to a Truck in the Terminal";
                        }
                        else
                        {
                            Model.CreatedBy = myHelper.GetLoggedInuser();
                            if (Model.DriverID == 0)
                            {
                                Model.DriverID = selectDefaultDriver.DriverID;
                            }
                            if(UserLoacation.EntryType=="Last Entry")
                            {
                                var CheckInterchange = db.ExitTrucks.Where(i => i.InterchangeNo == Model.InterchangeNo).FirstOrDefault();
                                if(CheckInterchange==null)
                                {
                                }
                                else
                                {
                                    var getInfo = db.TruckEntries.Where(i => i.TruckEntryId == CheckInterchange.TruckEntryId).FirstOrDefault();
                                    getInfo.Arrive = "Yes";
                                }
                                
                                Model.InterchangeNo = Model.InterchangeNo;
                                
                            }
                            getTruckRegisted.IsAvailable = false;
                            Model.UnitID = myHelper.getUserLocation();
                            db.TruckEntries.Add(Model);
                            await db.SaveChangesAsync();

                            if (UserLoacation.EntryType == "Last Entry")
                            {
                                Model.InterchangeNo = Model.InterchangeNo;
                                var getTruck = db.TruckEntries.Where(i => i.TruckID == Model.TruckID && i.status == false).FirstOrDefault();
                                WaitingArea waitingArea = new WaitingArea();
                                waitingArea.TruckEntryId = getTruck.TruckEntryId;
                                waitingArea.EntryDate = getTruck.DateArrival;
                                waitingArea.CreatedBy = myHelper.GetLoggedInuser();
                                db.WaitingAreas.Add(waitingArea);
                                await db.SaveChangesAsync();
                            }

                            TempData["Message"] = "Truck Added successfully";

                           

                        }
                      
                    }
                    return View("Index");
                }


            }
            else
            {
                //if (ModelState.IsValid)
                {
                    var Truck =await db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefaultAsync();
                    var CountTruck =await db.TruckEntries.Where(i => i.TruckEntryId == Id && i.status == false && i.IsDeleted == false).CountAsync();
                    if (CountTruck > 0)
                    {
                      //  Truck.TruckID = Model.TruckID;
                        Truck.DriverID = Model.DriverID;
                        
                        await db.SaveChangesAsync();
                        TempData["Message"] = " Driver Change Successfully";
                    }
                }
            }
            return View("Index");


        }
        
        [Authorize(Policy = "DeleteTruckPolicy")]
        public IActionResult DeleteTruckEntry(int Id)
        {
            return PartialView("DeleteTruckEntry");
        }
        [Authorize(Policy = "DeleteTruckPolicy")]
        [HttpPost]
        public async Task<IActionResult> DeleteTruckEntry(int Id, DeleteViewModel Model)
        {
            if (Id != 0)
            {

                if (ModelState.IsValid)
                {
                    var truckEntry = db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefault();
                    var truck = db.TruckRegisters.Where(i => i.TruckID == truckEntry.TruckID).FirstOrDefault();
                    var countTruckentry = db.ContainerAssignments.Where(i => i.TruckEntryId == Id).Count();
                    var checkWaitingArea = db.WaitingAreas.Where((i => i.TruckEntryId == Id)).Count();
                    if (countTruckentry>0)
                    {
                        TempData["ErrorMessage"] = "Sorry Truck Entry  " + truck.TruckNo + " Cannot be deleted Containers has already been assign to it";
                    }
                    else if(checkWaitingArea>0)
                    {
                        TempData["ErrorMessage"] = "Sorry Truck Entry  " + truck.TruckNo + " Cannot be deleted. Truck has Waiting Area Records";
                    }
                    else
                    {
                        truckEntry.DeleteReason = Model.DeleteReason;
                        truckEntry.IsDeleted = true;
                        truckEntry.DateDeleted = DateTime.UtcNow;
                        truckEntry.DeletedBy = myHelper.GetLoggedInuser();

                        truck.IsAvailable = true;
                        await db.SaveChangesAsync();
                        TempData["Message"] = "Entry for "+truck.TruckNo + " deleted Successfully";

                    }


                }
            }
            return View("index");
        }


        //Assign Containers
        [Authorize(Policy = "AssignConatinerPolicy")]
        public IActionResult AssignContainer(int Id)
        {
            var GetTruckID = db.TruckEntries.Where(i => i.TruckEntryId == Id && i.status==false).FirstOrDefault();
            var GetTruck = db.TruckRegisters.Where(i => i.TruckID == GetTruckID.TruckID).FirstOrDefault();
            if (Id > 0)
            {
                if (GetTruckID.status == false)
                {
                    ViewBag.Truck = Id;
                    return View();
                }
                else
                {
                    TempData["ErrorMessage"] = " Truck with No " + GetTruck.TruckNo + " is no longer at the terminal";
                    return View("Index");
                }

            }
            else
            {
                return View("Index");
            }
        }
        [HttpPost]
        public IActionResult SearchContainer(AssignContainerViewModel model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
       /*  =CDb.TmsSessionContainers.
                Join(CDb.TmsContainers,tc=>tc.ContainerId,sc=>sc.ContainerId,(tc,sc)=>tc).
                Join(CDb.TmsInvoiceContainers,sc=>sc.SessionContainerId,ic=>ic.SessionContainerId,(sc,ic)=>sc).*/


                //CDb.TmsContainers.Where(i => i.ContainerNumber == model.ContainerNo).Count();
                  var CountCon  =(from sc in CDb.TmsSessionContainers
                                   join ic in CDb.TmsInvoiceContainers on sc.SessionContainerId equals ic.SessionContainerId
                                   join tc in CDb.TmsContainers on sc.ContainerId equals tc.ContainerId
                                   join ip in CDb.TmsInvoices on ic.InvoiceId equals ip.InvoiceId
                                   join gi in CDb.TmsGaterecord on Convert.ToInt32(sc.SessionContainerId) equals gi.SessionContainerId
                                   where tc.ContainerNumber==model.ContainerNo && sc.TradeTypeId==3 && gi.GateRecordTypeId==1 
                                  select tc.ContainerNumber).Count();
                                                       
                //db.ContainerDetails.Where(i => i.ContainerNo == model.ContainerNo && i.status == false && i.IsDeleted == false && i.UnitID == getLocation).Count();
            ViewBag.Truck = model.TruckID;
            if (CountCon > 0)
            {
                var getContainer = CDb.TmsContainers.Where(i => i.ContainerNumber == model.ContainerNo).FirstOrDefault();
                var CountAssign = db.ContainerAssignments.Where(i => i.ContainerID == getContainer.ContainerId && i.TruckEntryId == model.TruckID).Count();
                if (CountAssign > 0)
                {
                    TempData["ErrorMessage"] = model.ContainerNo + " has already been added to this truck as partial";
                    return View("AssignContainer");
                }
                else
                {
                    ViewBag.containerNo = model.ContainerNo;
                    ViewBag.Truck = model.TruckID;
                    return View("AssignContainer");
                }

            }
            else
            {
                TempData["ErrorMessage"] = model.ContainerNo + " not found,  or as been already been Assigned to a Truck as Full or an Import Container.";
                return View("AssignContainer");
            }
        }
        [Authorize(Policy = "AssignConatinerPolicy")]
        public IActionResult AddContainer(int Id, int TId)
        {

            ViewBag.containerNo = Id;
            ViewBag.Truck = TId;
            return PartialView("AddContainer");
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        [HttpPost]
        public async Task<IActionResult> AddContainer(ContainerAssignment model)
        {
            if (ModelState.IsValid)
            {

                // var checkContainerStatus=from s in db.ContainerDetails where s.status==false    

                //var getContainer = db.ContainerDetails.Where(i => i.ContainerID == model.ContainerID).FirstOrDefault();
                var getContainer = CDb.TmsContainers.Where(i => i.ContainerId == model.ContainerID).FirstOrDefault();
                var getContainerAssignment = db.ContainerAssignments.Where(i => i.ContainerID == model.ContainerID && i.ContainerLoadingSatus== "Partial" &&i.GateinDate==model.GateinDate).FirstOrDefault();
                model.CreatedBy = myHelper.GetLoggedInuser();
                model.DateLoaded = model.DateLoaded;
               
                //getContainer.DateUnstuffing = model.DateLoaded;
                if(getContainerAssignment == null)
                {
                    if (model.ContainerLoadingSatus == "Full")
                    {
                        // getContainer.status = true;
                        

                    }
                    model.ContainerLoadingSatus = model.ContainerLoadingSatus;
                    
                }
                else if(getContainerAssignment.ContainerLoadingSatus == "Partial")
                {
                    model.ContainerLoadingSatus = "Partial";

                }

                var checkFull = db.ContainerAssignments.Where(i => i.ContainerID == model.ContainerID && i.IsDeleted == false && i.ContainerLoadingSatus == "Full" && i.GateinDate==model.GateinDate).FirstOrDefault();
                if(checkFull!=null)
                {
                    TempData["ErrorMessage"] = "Container already Assigned as full to a different Truck";

                }
                else if(getContainerAssignment!=null && model.ContainerLoadingSatus=="Full")
                {
                    TempData["ErrorMessage"] = "Container Status cant be assign as full whiles assign as partial to another Truck. Assign container as Partial";
                }
                else
                {
                   // if(model.size)
                    db.ContainerAssignments.Add(model);
                    await db.SaveChangesAsync();
                    ViewBag.Truck = model.TruckEntryId;
                    TempData["Message"] = "Conatiner Saved Successfully";
                }

                ViewBag.Truck = model.TruckEntryId;
                return View("AssignContainer");

            }
            else
            {
                ViewBag.Truck = model.TruckEntryId;
            }
            return View("AssignContainer");
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        public async Task<IActionResult> DeleteAssignment(int Id)
        {

            var GetRequest = db.ContainerAssignments.Where(i => i.AssignmentID == Id).FirstOrDefault();
            var GetEntry= db.TruckEntries.Where(i => i.TruckEntryId == GetRequest.TruckEntryId).FirstOrDefault();
            ViewBag.Truck = GetRequest.TruckEntryId;
            var GetTruck = db.TruckRegisters.Where(i => i.TruckID == GetEntry.TruckID).FirstOrDefault();
            var getContainer = db.ContainerDetails.Where(i => i.ContainerID == GetRequest.ContainerID).FirstOrDefault();
            if (GetEntry.status == false)
            {
                db.ContainerAssignments.Remove(GetRequest);
                // getContainer.status = false;
                //getContainer.DateUnstuffing = null;
                GetRequest.IsDeleted = true;
                GetRequest.DateDeleted = DateTime.UtcNow;
                GetRequest.DeletedBy = myHelper.GetLoggedInuser();
                await db.SaveChangesAsync();
                TempData["Message"] = "  Removed successful";

                return View("AssignContainer");
            }
            else
            {
                TempData["ErrorMessage"] = " Container can't be Removed. Truck is out of the terminal";
                return View("AssignContainer");
            }
        }

        public IActionResult WaitingArea(int Id)
        {
            var GetTruckID = db.TruckEntries.Where(i => i.TruckEntryId == Id && i.status == false).FirstOrDefault();
            var GetTruck = db.TruckRegisters.Where(i => i.TruckID == GetTruckID.TruckID).FirstOrDefault();
            if (Id > 0)
            {
                if (GetTruckID.status == false)
                {
                    ViewBag.Truck = Id;
                    return View("waitingArea");
                }
                else
                {
                    TempData["ErrorMessage"] = " Truck with No " + GetTruck.TruckNo + " is no longer at the terminal";
                    return View("index");
                }

            }
            else
            {
                return View("waitingArea");
            }
        }

        public IActionResult AddWaitingTruck(int Id,int TruckEntryId)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckEntryID = TruckEntryId;
            if (Id == 0)
            {
                WaitingArea NewTruck = new WaitingArea();
                return PartialView("AddTruckWaitingEntry", NewTruck);

            }
            else
            {
                ViewBag.WaitingAreaID = Id;
                var Truck = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault();
                return PartialView("EditTruckWaitingEntry", Truck);
            }
            // return View();
        }

        public async Task<IActionResult>AddWaitingEntryDate(int Id, WaitingArea model)
        {
            try
            {
                ViewBag.Truck = model.TruckEntryId;
                if (Id ==0)
                {
                    
                    {
                        var getWaitingEntry = db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId).Count();
                        var getWaitingcount = db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId && i.ExitDate == null).Count();
                        var getwaitingDetails = db.WaitingAreas.Where(i => i.TruckEntryId == model.TruckEntryId).OrderByDescending(i=>i.ExitDate).FirstOrDefault();

                        if (getWaitingEntry > 0)
                        {
                            if (getWaitingcount > 0)
                            {
                                TempData["ErrorMessage"] = " Truck still at waiting Area";
                                ViewBag.Truck = model.TruckEntryId;
                            }
                            else
                            {
                                if(model.EntryDate<getwaitingDetails.ExitDate)
                                {
                                    TempData["ErrorMessage"] = " Entry Date "+model.EntryDate.ToShortDateString()+ "can be lessthan the last Exit date "+Convert.ToDateTime(getwaitingDetails.ExitDate).ToString("dd MMM, yyyy");
                                }
                                else
                                {
                                    var getTruckWaiting = db.WaitingAreas.Where(i =>
                                            i.TruckEntryId == model.TruckEntryId && i.EntryDate == model.EntryDate)
                                        .FirstOrDefault();
                                    if (getTruckWaiting != null)
                                    {
                                        TempData["ErrorMessage"] = " Truck Entry Already Saved";
                                    }
                                    else
                                    {
                                        var getTransferNote= await db.TransferNotes.Where(i => i.TruckEntryId == model.TruckEntryId && i.arrivalStatus==false).FirstOrDefaultAsync();
                                        
                                        
                                        TimeSpan getTime=TimeSpan.Parse(model.EntryDate.ToString("HH:mm:ss"));
                                        DateTime myDate = getwaitingDetails.ExitDate.Value.Date;
                                        DateTime finalDateValue = myDate + getTime;
                                        
                                        model.CreatedBy = myHelper.GetLoggedInuser();
                                        model.EntryDate = finalDateValue;
                                        model.InvoiceNo = "";
                                        db.WaitingAreas.Add(model);

                                        if (getTransferNote != null)
                                        {
                                            getTransferNote.arrivalStatus = true;
                                             db.TransferNotes.Update(getTransferNote);
                                        }
                                        await db.SaveChangesAsync();
                                        TempData["Message"] = " Truck Entry Added";
                                    }
                            }
                                
                                ViewBag.Truck = model.TruckEntryId;

                            }

                        }
                        else
                        {
                            var getTransferNote= await db.TransferNotes.Where(i => i.TruckEntryId == model.TruckEntryId && i.arrivalStatus==false).FirstOrDefaultAsync();

                            var getTruckInfo = await db.TruckEntries.Where(i => i.TruckEntryId == model.TruckEntryId)
                                .FirstOrDefaultAsync();
                            TimeSpan getTime=TimeSpan.Parse(model.EntryDate.ToString("HH:mm:ss"));
                            DateTime myDate = getTruckInfo.DateArrival.Date;
                            DateTime finalDateValue = myDate + getTime;
                            model.CreatedBy = myHelper.GetLoggedInuser();
                            model.EntryDate =finalDateValue;
                            model.InvoiceNo = "";
                            db.WaitingAreas.Add(model);
                            
                            if (getTransferNote != null)
                            {
                                getTransferNote.arrivalStatus = true;
                                db.TransferNotes.Update(getTransferNote);
                            }
                            await db.SaveChangesAsync();
                            TempData["Message"] = " Truck Entry Added";
                            ViewBag.Truck = model.TruckEntryId;
                        }

                    }
                   
                }
                else
                {
                    if (ModelState.IsValid)
                    {
                        
                        var getWaitingcount = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault();
                        var getTruckTerminalEntry = db.TruckEntries.Where(i => i.TruckEntryId == getWaitingcount.TruckEntryId).FirstOrDefault();

                        if (getTruckTerminalEntry.DateArrival < model.EntryDate)
                        {

                            getWaitingcount.EntryDate = model.EntryDate;
                               
                                await db.SaveChangesAsync();
                                TempData["Message"] = " Truck Entry Edited successfully";
                                ViewBag.Truck = getWaitingcount.TruckEntryId;

                            

                        } 
                        else
                        {
                           
                            TempData["ErrorMessage"] = " Truck Terminal Date cannot be greater than Waiting Area Entry Date";
                            ViewBag.Truck = getWaitingcount.TruckEntryId;
                        }

                    }
                    else
                    {
                        ViewBag.Truck = model.TruckEntryId;
                    }
                }

            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = e.Message;
            }
            

            return View("waitingArea");
        }

        public IActionResult AddWaitingTruckExit(int Id, int TruckEntryId)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckEntryID = TruckEntryId;
            ViewBag.WaitingID = Id;
            if (Id == 0)
            {
                WaitingArea NewTruck = new WaitingArea();
                return PartialView("AddTruckWaitingExit", NewTruck);

            }
            else
            {
                ViewBag.WaitingAreaID = Id;
                var Truck = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault();
                return PartialView("AddTruckWaitingExit", Truck);
            }
            // return View();
        }


        public async Task<IActionResult> AddWaitingExitDate(int Id, WaitingArea model)
        {
            try
            {
                ViewBag.Truck = model.TruckEntryId;
           
                var getWaitingcount = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault(); var getTruckTerminalEntry = db.TruckEntries.Where(i => i.TruckEntryId == getWaitingcount.TruckEntryId).FirstOrDefault();

                if (getWaitingcount.EntryDate <= model.ExitDate)
                {
                    if (string.IsNullOrEmpty(model.InvoiceNo))
                    {
                        TempData["ErrorMessage"] = "Invoice Number cannot null";
                    }
                    else
                    {
                        
                        if (model.PayableDays == model.DaysPaid)
                        {
                            getWaitingcount.ExitDate = model.ExitDate;
                            getWaitingcount.PayableDays = model.PayableDays;
                            getWaitingcount.DaysSpent = model.DaysSpent;
                            getWaitingcount.DaysPaid = model.DaysPaid;
                            getWaitingcount.InvoiceNo = model.InvoiceNo;
                            await db.SaveChangesAsync();
                            TempData["Message"] = " Truck Exit Day Added successfully";
                            ViewBag.Truck = getWaitingcount.TruckEntryId;
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "DaysPaid should be equal to Payable Days";
                            ViewBag.Truck = getWaitingcount.TruckEntryId;
                        }
                            
                    }

                }
                else
                {

                    TempData["ErrorMessage"] = " Truck Terminal Date cannot be greater than Waiting Area Entry Date";
                    ViewBag.Truck = getWaitingcount.TruckEntryId;
                }
            }
            catch (Exception e)
            {
                TempData["ErrorMessage"] = "Error Message: "+e.Message;

            } 
            
            return View("waitingArea");
                
        }

        public IActionResult AddOutstandingDaysPaymentInfo(int Id, int TruckId, int Days)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckEntryID = Id;
            ViewBag.WaitingID = Id;
            ViewBag.Days = Days;
            if (Id == 0)
            {
                WaitingArea NewTruck = new WaitingArea();
                return PartialView("AddOutStandingDays", NewTruck);

            }
            else
            {
                ViewBag.WaitingAreaID = Id;
               // var Truck = db.TruckEntries.Where(i => i.TruckEntryId == Id).FirstOrDefault();
                return PartialView("AddOutStandingDays");
            }
            // return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddOutstandingDaysPaymentInfo(OutstandingDays model)
        {
            model.CreatedBy = myHelper.GetLoggedInuser();
            db.outstandingDays.Add(model);
            await db.SaveChangesAsync();
            return View("index");
            
        }

        public IActionResult ExitedWithoutPayment()
        {
            return View();
        }

        public IActionResult UpdateExitedWithoutPayment(int Id, int TruckEntryId)
        {
            ViewBag.DriverID = 0;
            ViewBag.TruckEntryID = TruckEntryId;
            ViewBag.WaitingID = Id;
            if (Id == 0)
            {
                WaitingArea NewTruck = new WaitingArea();
                return PartialView("UpdateExitedWithoutPayment", NewTruck);

            }
            else
            {
                ViewBag.WaitingAreaID = Id;
                var Truck = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault();
                ViewBag.TruckEntryID = Truck.TruckEntryId;
                return PartialView("UpdateExitedWithoutPayment", Truck);
            }
            // return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateExitedWithoutPayment(int Id, WaitingArea model)
        {
            ViewBag.Truck = model.TruckEntryId;

            var getWaitingcount = db.WaitingAreas.Where(i => i.WaitingID == Id).FirstOrDefault();
            var getTruckTerminalEntry = db.TruckEntries.Where(i => i.TruckEntryId == getWaitingcount.TruckEntryId).FirstOrDefault();

            if (getWaitingcount.EntryDate <= model.ExitDate)
            {

                getWaitingcount.ExitDate = model.ExitDate;
                getWaitingcount.PayableDays = model.PayableDays;
                getWaitingcount.DaysSpent = model.PayableDays;
                getWaitingcount.DaysPaid = model.DaysPaid;
                getWaitingcount.InvoiceNo = model.InvoiceNo;
                await db.SaveChangesAsync();
                TempData["Message"] = " Truck Exit Day Added successfully";
                ViewBag.Truck = getWaitingcount.TruckEntryId;



            }
            else
            {

                TempData["ErrorMessage"] = " Truck Terminal Date cannot be greater than Waiting Area Entry Date";
                ViewBag.Truck = getWaitingcount.TruckEntryId;
            }

            return View("ExitedWithoutPayment");
        }


        //check and get interchange
        public JsonResult GetInterchange(int TruckID)
        {
            var getinterchange = db.ExitTrucks.Where(i => i.TruckEntry.TruckRegister.TruckID == TruckID && i.InterchangeNo != null).Include(i => i.TruckEntry.TruckRegister).OrderByDescending(i => i.DateExit).FirstOrDefault();

            var interchange = getinterchange.InterchangeNo;
            var getdriverId = getinterchange.TruckEntry.DriverID;
            return Json(new { TruckInterchange = interchange,DriverID=getdriverId });
        }


        public IActionResult AllAssignedContainers()
        {
            return View();
        }
        
        public IActionResult AllAssignedContainers2()
        {
            return View();
        }
        
       // [HttpPost]
        public async Task<IActionResult> GetAssignedContainersServerSide(DataTableRequest model)
        {
            var userName = User.Identity.Name;
            var staff = db.Users.Where(i => i.UserName == userName).FirstOrDefault();
            // Extract parameters from the model
            var searchValue = model.Search?.Value;
            var start = model.Start;
            var length = model.Length;
            // Add logic to extract other parameters like search keyword, sort column & direction
    
            // Calculate the page number
            var pageNumber = (start / length) + 1;
    
            // Fetch the data slice from the database based on the DataTable parameters
            var dataQuery = db.ContainerAssignments.Where(i => i.IsDeleted == false && i.TruckEntry.UnitID == staff.Location)
                .Include(i => i.CreatedBy).Include(i=>i.TruckEntry)
                .Include(i => i.TruckEntry.Unit).Include(i => i.TruckEntry.TruckRegister)
                .Include(i => i.TruckEntry.Driver).OrderByDescending(i => i.DateLoaded).AsQueryable();
            
            if (User.IsInRole("Admin"))
            {
                dataQuery = db.ContainerAssignments.Where(i => i.IsDeleted == false && i.TruckEntry.UnitID == staff.Location)
                    .Include(i => i.CreatedBy).Include(i=>i.TruckEntry)
                    .Include(i => i.TruckEntry.Unit).Include(i => i.TruckEntry.TruckRegister)
                    .Include(i => i.TruckEntry.Driver).OrderByDescending(i => i.DateLoaded).AsQueryable();
                
            }
            
            // Apply search
            if (!string.IsNullOrEmpty(searchValue))
            {
                dataQuery = dataQuery.Where(i => 
                    i.TruckEntry.TruckRegister.TruckNo.Contains(searchValue) ||
                    i.containerNo.Contains(searchValue) ||
                    i.TruckEntry.Driver.FirstName.Contains(searchValue) ||
                    i.TruckEntry.Driver.LastName.Contains(searchValue));
            }
            var recordsTotal = await dataQuery.CountAsync();
            
            // Apply filtering based on the search keyword if needed
            // Apply sorting
            dataQuery = dataQuery.Skip(start).Take(length);
            var dataPage = await dataQuery
                .Skip(start)
                .Take(length)
                .ToListAsync();

            var data = await dataQuery.ToListAsync();

            // Create a response model including the total record count and the filtered record count
            var response = new DataTableResponse
            {
                Draw = model.Draw,
                RecordsTotal =recordsTotal, //await db.ContainerAssignments.CountAsync(),
                RecordsFiltered =recordsTotal, //await db.ContainerAssignments.CountAsync(), // Adjust if you have filtering
                Data = data.Select((u,index) => new {
                    // Map your data to the expected format
                    No = start + index + 1,
                    ContainerNo = u.containerNo,
                    containerSize=u.ContainerSize,
                    dateLoaded=u.DateLoaded,
                    containerLoadingSatus=u.ContainerLoadingSatus,
                    truckNo=u.TruckEntry.TruckRegister.TruckNo,
                    DriverName=u.TruckEntry.Driver.FirstName.ToUpper()+" "+u.TruckEntry.Driver.LastName.ToUpper(),
                    TruckEntryDate=u.TruckEntry.DateArrival.ToString("dd MMM, yyyy hh:mm").ToUpper(),
                    Location=u.TruckEntry.Unit.UnitName.ToUpper(),
                    DateCreated=u.DateCreated.ToString("dd MMM, yyyy").ToUpper(),
                    AssignedBy=u.CreatedBy.FirstName.ToUpper()+" "+u.CreatedBy.LastName.ToUpper()
                    
                    
                    // Add other fields as per your columns setup
                }).ToList()
            };

            return Json(response);
        }
        
         [HttpPost]
        public async Task<IActionResult> GetAssignedContainersServerSide2( DataTableRequest model)
        {
            var query = db.ContainerAssignments.AsQueryable();

            // Filtering logic here (if you have search functionality)
            if (!string.IsNullOrEmpty(model.Search?.Value))
            {
                query = query.Where(c => c.containerNo.Contains(model.Search.Value) 
                                         || c.TruckEntry.Driver.FirstName.Contains(model.Search.Value)
                                         || c.TruckEntry.Driver.LastName.Contains(model.Search.Value));
            }

            // Sorting logic here
            var columnIndex = model.Order[0].Column;
            var sortDirection = model.Order[0].Dir;
            var columnName = model.Columns[columnIndex].Data;
            query = ApplySorting(query, columnName, sortDirection);

            var totalRecords = await query.CountAsync();
            var data = await query.Skip(model.Start).Take(model.Length).ToListAsync();

            var responseData = data.Select((container, index) => new
            {
                No = model.Start + index + 1, // Auto-generated numbering
                ContainerNo = container.containerNo,
                ContainerSize = container.ContainerSize,
                DateLoaded = container.DateLoaded.ToString("dd MMM, yyyy hh:mm"),
                ContainerLoadingSatus = container.ContainerLoadingSatus,
                TruckNo = container.TruckEntry.TruckRegister.TruckNo,
                DriverName = $"{container.TruckEntry.Driver.FirstName} {container.TruckEntry.Driver.LastName}",
                TruckEntryDate = container.TruckEntry.DateArrival.ToString("dd MMM, yyyy hh:mm"),
                Location = container.TruckEntry.Unit.UnitName,
                DateCreated = container.DateCreated.ToString("dd MMM, yyyy"),
                AssignedBy = $"{container.CreatedBy.FirstName} {container.CreatedBy.LastName}"
            }).ToList();

            var response = new DataTableResponse
            {
                Draw = model.Draw,
                RecordsTotal = totalRecords,
                RecordsFiltered = totalRecords, // Adjust if you implement filtering
                Data = responseData
            };

            return Json(response);
        }
        
        private IQueryable<ContainerAssignment> ApplySorting(IQueryable<ContainerAssignment> query, string columnName, string sortDirection)
        {
            // Implement sorting based on columnName and sortDirection
            // This is just a placeholder; you'll need to implement sorting based on your actual requirements
            // Example:
            // if (columnName == "ContainerNo" && sortDirection == "asc")
            //     return query.OrderBy(c => c.containerNo);
            // else if (columnName == "ContainerNo" && sortDirection == "desc")
            //     return query.OrderByDescending(c => c.containerNo);

            return query; // Default return, adjust as necessary
        }

    }
}
