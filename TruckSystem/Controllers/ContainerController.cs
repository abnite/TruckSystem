using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;
using TruckSystem.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize (Roles = "Admin, Operation")]
    public class ContainerController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;

        public ContainerController(TruckDbContext db, DataHelper myHelper)
        {

            this.db = db;
            this.myHelper = myHelper;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        [Authorize(Policy = "AddContainerPolicy")]
        public IActionResult AddContainer(int Id)
        {
            if (Id == 0)
            {
                ContainerDetail NewContainer = new ContainerDetail();
                return PartialView("AddContainer", NewContainer);

            }
            else
            {
                var Container = db.ContainerDetails.Where(i => i.ContainerID == Id).FirstOrDefault();
                return PartialView("EditContainer", Container);
            }
            // return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddContainer(int Id, ContainerDetail Model)
        {
            if (Id == 0)
            {
                if (ModelState.IsValid)
                {
                   /*  var ContainerkCount = db.ContainerDetails.Where(i => (i.ContainerID == Id) && (i.status == false)).Count();
                    if (ContainerkCount > 0)
                    {
                        TempData["ErrorMessage"] = Model.ContainerNo + " is still in the Terminal";
                    }
                    else
                    {
                       Model.CreatedBy = myHelper.GetLoggedInuser();
                        Model.ContainerNo = Model.ContainerNo.ToUpper();
                        Model.DeliveringTruckNo = Model.DeliveringTruckNo.ToUpper();
                        Model.UnitID = myHelper.getUserLocation();
                        Model.VesselName = Model.VesselName.ToUpper();
                        db.ContainerDetails.Add(Model);
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.ContainerNo + "  Saved Successfully";

                       
                    } */
                    return View("Index");
                }


            }
            else
            {
                if (ModelState.IsValid)
                {
                    var Container = db.ContainerDetails.Where(i => i.ContainerID == Id).FirstOrDefault();
                  /*  var ContainerkCount = db.ContainerDetails.Where(i => i.ContainerID == Id && i.status == false && i.IsDeleted == false).Count();
                    if (ContainerkCount > 0)
                    {
                        Container.ContainerNo = Model.ContainerNo.ToUpper();
                        Container.size = Model.size;
                        Container.DeliveringTruckNo = Model.DeliveringTruckNo.ToUpper();
                        Container.DateArrival = Model.DateArrival;
                        Container.VesselName = Model.VesselName.ToUpper();
                        await db.SaveChangesAsync();
                        TempData["Message"] = Model.ContainerNo + " Container Edited Successfully";
                    }*/
                }
                else
                {
                    TempData["Message"] = Model.ContainerNo + " Container cannot be Edited";
                }
                return View("Index");
            }
            return View("Index");
        }

        [HttpGet]
        [Authorize(Policy = "DeleteContainerPolicy")]
        public IActionResult DeleteContainer(int Id)
        {
            if (Id == 0)
            {

                return PartialView("DeleteContainer");

            }
            else
            {
                var Truck = db.Trucks.Where(i => i.TruckId == Id).FirstOrDefault();
                return PartialView("DeleteContainer");
            }
            // return View();
        }


        [HttpPost]
        [Authorize(Policy = "DeleteContainerPolicy")]
        public async Task<IActionResult> DeleteContainer(int Id, ContainerDetail Model)
        {
            var Container = db.ContainerDetails.Where(i => i.ContainerID == Id).FirstOrDefault();
            var CountContainer = db.ContainerDetails.Where(i => i.ContainerID == Id /*&& i.status == false */&& i.IsDeleted == false).Count();
            if (CountContainer > 0)
            {
                Container.IsDeleted = true;
                Container.DateDeleted = DateTime.UtcNow;
                Container.DeletedBy = myHelper.GetLoggedInuser();
                Container.DeleteReason = Model.DeleteReason;
                await db.SaveChangesAsync();
                TempData["Message"] = Container.ContainerNo + " Conatiner Deleted Successfully";
                return View("Index");
            }
            else
            {
                TempData["Message"] = Container.ContainerNo + " Container was not Deleted due to an Error";
                return View("Index");
            }
        }
    }  
}
