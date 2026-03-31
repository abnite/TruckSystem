using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Data;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    public class UserController : Controller
    {
        public UserManager<ApplicationUser> UserManager;
        public SignInManager<ApplicationUser> SignInManager;
        public readonly RoleManager<ApplicationRoles> RoleManager;
        public readonly TruckDbContext Db;
        public UserController(UserManager<ApplicationUser> UserManager, SignInManager<ApplicationUser> SignInManager,
            RoleManager<ApplicationRoles> RoleManager, TruckDbContext Db)
        {
            this.SignInManager = SignInManager;
            this.RoleManager = RoleManager;
            this.UserManager = UserManager;
            this.Db = Db;

        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
    }
}
