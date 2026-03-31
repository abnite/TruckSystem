using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.ApplicationClass;
using TruckSystem.Data;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly TruckDbContext db;
        private readonly DataHelper myHelper;
        private Random rnd = new Random();
        public DashboardController(TruckDbContext db, DataHelper myHelper)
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
        public JsonResult TruckEntryChart()
        {
            var userName = User.Identity.Name;
            var staff = db.Users.Where(i => i.UserName == userName).FirstOrDefault();

            var Results = (from i in db.TruckEntries where i.UnitID == staff.Location &&i.IsDeleted==false 
                && i.DateArrival.Year == DateTime.Now.Year orderby i.DateArrival.Month group i by i.DateArrival.ToString("MMM")
                into r select new { Month = r.Key, Count = r.Count() });
            List<TruckEntryChartDetails> TruckEntryDetails = new List<TruckEntryChartDetails>();
            foreach (var a in Results)
            {
                TruckEntryChartDetails chart = new TruckEntryChartDetails();
                chart.Count = a.Count;
                chart.Month = a.Month;
                TruckEntryDetails.Add(chart);
            }
            return Json(new { success = true, JResults = Results });
        }

        //Chart for Unstuffed Containers

        [HttpGet]
        public JsonResult UnstuffedContainersChart()
        {
            var userName = User.Identity.Name;
            var staff = db.Users.Where(i => i.UserName == userName).FirstOrDefault();

            var Results = (from i in db.ContainerDetails where /*i.UnitID == staff.Location &&*/ i.IsDeleted == false && i.DateArrival.Year == DateTime.Now.Year /*&& i.status==true*/ orderby i.DateArrival.Month group i by i.DateArrival.ToString("MMM") into r select new { Month = r.Key, Count = r.Count() });
            List<ContainerUnstuffedChartDetails> UnstuffedContainersDetails = new List<ContainerUnstuffedChartDetails>();
            foreach (var a in Results)
            {
                ContainerUnstuffedChartDetails chart = new ContainerUnstuffedChartDetails();
                chart.Count = a.Count;
                chart.Month = a.Month;
                UnstuffedContainersDetails.Add(chart);
            }
            return Json(new { success = true, JResults = Results });
        }
        public class TruckEntryChartDetails
        {
            public int Count { get; set; }
            public string Month { get; set; }
        }
        public class ContainerUnstuffedChartDetails
        {
            public int Count { get; set; }
            public string Month { get; set; }
        }
    }
}
