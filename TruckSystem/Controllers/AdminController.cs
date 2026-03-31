using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TruckSystem.Data;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    public class AdminController : Controller
    {

        private UserManager<ApplicationUser> userManager;
        private IPasswordHasher<UpdateUser> passwordHasher;

        public AdminController(UserManager<ApplicationUser> usrMgr, IPasswordHasher<UpdateUser> passwordHash)
        {
            userManager = usrMgr;
            passwordHasher = passwordHash;
        }
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> _editUser(string id)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            if (user != null)
                return View(user);
            else
                return RedirectToAction("Index");
        }
    }
}
