using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize]
    public class TrucksController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public TrucksController(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Policy = "AddTruckPolicy")]
        public IActionResult AddTruck(int Id)
        {
            if (Id == 0)
            {
                Truck NewTruck = new Truck();
                return PartialView("AddTruck", NewTruck);

            }
            else
            {
                var Truck = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
                return PartialView("EditTruck",Truck);
            }
            // return View();
        }
            [HttpGet]
        [Authorize(Policy = "DeleteTruckPolicy")]
        public IActionResult DeleteTruck(int Id)
            {
                if (Id == 0)
                {
               
                    return PartialView("DeleteTruck");

                }
                else
                {
                    var Truck = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
                    return PartialView("DeleteTruck");
                }
                // return View();
            }

        [HttpPost]
        public async Task<IActionResult> AddTruck(int Id, Truck Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                    var TruckCount = db.Trucks.Where(i => (i.TruckNo == Model.TruckNo) && (i.status == false)).Count();
                    if (TruckCount > 0)
                    {
                        TempData["ErrorMessage"] = Model.TruckNo + " is still at the Terminal";
                    }
                    else
                    {
                        Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.TruckNo = Model.TruckNo.ToUpper();
                        Model.DriverName = Model.DriverName.ToUpper();
                        Model.UnitID = myHelper.getUserLocation();
                        db.Trucks.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.TruckNo + "  Saved Successfully";

                        
                    }
                    return View("Index");
                }


            }
            else
            {
               if(ModelState.IsValid)
                {
                    var Truck = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();                                  
                    var CountTruck = db.Trucks.Where(i => i.TruckNo == Model.TruckNo && i.status == false&&i.IsDeleted==false).Count();
                    if(CountTruck>0)
                    {
                        Truck.TruckNo = Model.TruckNo;
                        Truck.DriverName = Model.DriverName;
                        Truck.AxleType = Model.AxleType;
                        Truck.DateArrival = Model.DateArrival;
                               await db.SaveChangesAsync();
                        TempData["Message"] = Model.TruckNo + " truck Edited Successfully";
                    }
                }
            }return View("Index"); 


        }

        public async Task<IActionResult> DeleteTruck(int Id, Truck Model)
        {
            var Truck = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
            var CountTruck = db.Trucks.Where(i => i.TruckId == Id && i.status == false && i.IsDeleted == false).Count();
            if (CountTruck > 0)
            {
                Truck.IsDeleted = true;
                Truck.DateDeleted = DateTime.UtcNow;
                Truck.DeletedBy = myHelper.GetLoggedInuser();
                Truck.DeleteReason = Model.DeleteReason;
                await db.SaveChangesAsync();
                TempData["Message"] = Truck.TruckNo + " Truck Deleted Successfully";
                return View("Index");
            }
            else
            {
                TempData["Message"] = Truck.TruckNo + " Truck was not Deleted due to an Error";
                return View("Index");
            }
        }

        //Assign Containers
        [Authorize(Policy = "AssignConatinerPolicy")]
        public IActionResult AssignContainer(int Id)
        {
            var GetTruck = db.Trucks.Where(i => i.TruckId == Id && i.status == false).FirstOrDefault();
            if (Id > 0)
            {
                if(GetTruck.status==false)
                {
                    ViewBag.Truck = Id;
                    return View();
                }
                else
                {
                    TempData["ErrorMessage"] =" Truck with No "+ GetTruck.TruckNo + " is no longer at the terminal";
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
            var CountCon = db.ContainerDetails.Where(i => i.ContainerNo == model.ContainerNo /*&& i.status == false && i.IsDeleted == false && i.UnitID==getLocation*/).Count();
            ViewBag.Truck = model.TruckID;
            if (CountCon>0)
            {
                var CountAssign = db.Assignments.Where(i => i.ContainerDetail.ContainerNo == model.ContainerNo && i.TruckId == model.TruckID).Count();
                if(CountAssign>0)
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
                
            }else
            {
                TempData["ErrorMessage"] = model.ContainerNo + " not found or as been already been Assigned to a Truck Full";
                return View("AssignContainer");
            }
        }
        public IActionResult AddContainer(int Id,int TId, int SessionConID, DateTime Gatein, int DeliveryOrderId)
        {
            
            ViewBag.containerNo = Id;
            ViewBag.Truck = TId;
            ViewBag.SessionContainerID = SessionConID;
            ViewBag.SessionContainerID = SessionConID;
            ViewBag.DeliveryOrderId = DeliveryOrderId;
            ViewBag.Gatein = Gatein;
            return PartialView("AddContainer");
        }

        [HttpPost]
        public async Task<IActionResult> AddContainer(Assignment model)
        {
            if(ModelState.IsValid)
            {

                // var checkContainerStatus=from s in db.ContainerDetails where s.status==false    
                
                var getContainer = db.ContainerDetails.Where(i => i.ContainerID == model.ContainerID).FirstOrDefault();
                model.CreatedBy = myHelper.GetLoggedInuser();
                model.DateLoaded = model.DateLoaded;
                if (model.ContainerLoadingSatus == "Full")
                {
                   // getContainer.status = true;
                   
                }
               // getContainer.DateUnstuffing = model.DateLoaded;

                db.Assignments.Add(model);
                await db.SaveChangesAsync();
                ViewBag.Truck = model.TruckId;
                TempData["Message"] = "Conatiner Saved Successfully";
                return View("AssignContainer");

            }
            return View("AssignContainer");
        }

        [Authorize(Policy = "AssignConatinerPolicy")]
        public async Task<IActionResult> DeleteAssignment(int Id)
        {

            var GetRequest = db.Assignments.Where(i => i.AssignmentID == Id).FirstOrDefault();
            ViewBag.Truck = GetRequest.TruckId;
            var GetTruck = db.Trucks.Where(i => i.TruckId == GetRequest.TruckId && i.status == false).FirstOrDefault();
            if (GetTruck.status == false)
            { 
            db.Assignments.Remove(GetRequest);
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
        [Authorize(Roles = "Admin, Security")]
       
        public IActionResult ExitTruck()
        {
            ViewBag.Truck = 0;
            return View();
        }
        public IActionResult SearchTruck(Truck model)
        {
            int getLocation = myHelper.getUserLocation();
            // var checkCon=from s in db.ContainerDetails join a in db.Assignments on s.ContainerID equals a.ContainerID 
            var TruckCount = db.Trucks.Where(i => i.TruckNo == model.TruckNo && i.status == false && i.IsDeleted==false&&i.UnitID==getLocation).Count();
            var GetTruckId = db.Trucks.Where(i => i.TruckNo == model.TruckNo).FirstOrDefault();

           
            if (TruckCount > 0)
            {
                ViewBag.Truck = GetTruckId.TruckId;
                return View("ExitTruck");
                

            }
            else
            {
                ViewBag.Truck = 0;
               TempData["ErrorMessage"] = model.TruckNo + " Truck is not at the Terminal. No Record Found";
                return View("ExitTruck");
            }
        }
        [Authorize(Policy = "ExitTruckPolicy")]
        public async  Task<IActionResult> TruckExit(int Id)
        {
            var GetTruckId = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
            var GetContainerId = db.Assignments.Where(i => i.TruckId == Id).ToList();
            foreach(var ConId in GetContainerId)
            {
                var GetContainerInfo = db.ContainerDetails.Where(i => i.ContainerID == ConId.ContainerID).FirstOrDefault();
               // GetContainerInfo.status = true;
            }
            GetTruckId.status = true;
            await db.SaveChangesAsync();
            return View("ExitTruck");
        }
    }
}
