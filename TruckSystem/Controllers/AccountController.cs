using System;
using System.Collections.Generic;
using TruckSystem.ApplicationClass; 
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TruckSystem.Data;
using TruckSystem.Models;
using TruckSystem.ViewModels;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TruckSystem.Controllers
{
    
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> SignInManager;
        public readonly RoleManager<ApplicationRoles> RoleManager;
        public readonly TruckDbContext Db;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> SignInManager,
            RoleManager<ApplicationRoles> RoleManager, TruckDbContext Db)
        {
            this.SignInManager = SignInManager;
            this.RoleManager = RoleManager;
            this.userManager = userManager;
            this.Db = Db;

        }
        //  [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await SignInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
       // [HttpGet]
        //[Authorize(Roles = "Admin")]
       /* public IActionResult AddUser()
        {
            return View();
        }*/
       
       [HttpGet]
       [Authorize(Roles = "Admin")]
       public async Task<IActionResult> AddUser(string searchString,int? pageNumber)
       {
           const int pageSize = 10;   // or move to config
           if (searchString != null)
           {
               pageNumber = 1;
           }
           ViewData["CurrentFilter"] = searchString;
           
           IQueryable<ApplicationUser> usersIQ = Db.Users.AsNoTracking();

           // Apply search
           if (!string.IsNullOrWhiteSpace(searchString))
           {
               usersIQ = usersIQ.Where(u =>
                   u.UserName.Contains(searchString) ||
                   u.FirstName.Contains(searchString) ||
                   u.LastName .Contains(searchString));
           }

           var pagedUsers = await ApplicationClass.PaginatedList<ApplicationUser>
               .CreateAsync(
                   usersIQ.OrderBy(u => u.UserName),
                   pageNumber ?? 1,
                   pageSize);

           return View(pagedUsers);
       }
        
       
        
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddNewUser(string Id)
        {
            if (Id == null)
            {

                return PartialView("_AddNewUser");
            }
            else
            {
                ApplicationUser user = await userManager.FindByIdAsync(Id);

                //var Asset = db.Assets.Where(i => i.AssetId == Id).FirstOrDefault();
                var UsersAccount = Db.Users.Where(i => i.Id == Id).FirstOrDefault();

                return PartialView("_editUser", UsersAccount);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddNewUser(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
               // var getSteff = Db.Staffs.Where(i => i.StaffNo == model.UserName).FirstOrDefault();
                var user = new ApplicationUser { UserName = model.UserName, FirstName = model.FirstName, LastName = model.LastName, Email = model.EmailAddress,Location=model.Location };
                var result = await userManager.CreateAsync(user, "Password1");
                if (result.Succeeded)
                {

                    ApplicationRoles Role = RoleManager.FindByNameAsync(model.Roles).Result;
                    if (Role != null)
                    {

                        //First Check If User is Already In role
                        var CheckUserIsInRole = userManager.IsInRoleAsync(user, Role.Name).Result;
                        if (CheckUserIsInRole == false)
                        {
                            var getUser = Db.Users.Where(i => i.UserName == model.UserName).FirstOrDefault();
                            var checkUserHasRole = Db.UserRoles.Where(i => i.UserId == getUser.Id).FirstOrDefault();
                            if (checkUserHasRole != null)
                            {
                                var r = Db.Roles.Where(i => i.Id == checkUserHasRole.RoleId).FirstOrDefault();
                                await userManager.RemoveFromRoleAsync(user, r.Name);
                                await userManager.AddToRoleAsync(user, Role.Name);
                                TempData["Message"] = "  Role Assigned Successfully";
                            }
                            else
                            {
                                await userManager.AddToRoleAsync(user, Role.Name);
                                TempData["Message"] = "  Role Assigned Successfully";
                            }
                        }
                    }

                    //await SignInManager.SignInAsync(user, isPersistent: false);
                    TempData["Message"] = "  User Added and Role Assigned Successfully";
                    return View("AddUser");

                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
           // return View("AddUser");
            return RedirectToAction("AddUser");
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(ApplicationUser model)
        {
            var getUser = Db.Users.Where(i => i.UserName == model.UserName).FirstOrDefault();

            getUser.FirstName = model.FirstName;
            getUser.LastName = model.LastName;
            getUser.Location = model.Location;
            getUser.Email = model.Email;

            await Db.SaveChangesAsync();
            TempData["Message"] = "  User updated Successfully";
            //return View("AddUser");
            return RedirectToAction("AddUser");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.UserName, FirstName = model.UserName, LastName = model.UserName };
                var result = await userManager.CreateAsync(user, "Password1");
                if (result.Succeeded)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {

                var result = await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {

                    return RedirectToAction("index", "Dashboard");
                }

                ModelState.AddModelError(string.Empty, " Invalid Login Details");

            }
            return View(model);
        }

        [HttpGet]
        public IActionResult GetRoles(string Id)
        {
            var getUser = Db.Users.Where(i => i.Id == Id).FirstOrDefault();
            ViewBag.GetUser = getUser.UserName;
            return PartialView("_addRole");

        }

        [HttpPost]
        public async Task<IActionResult> AddRole(string Id, RoleViewModel model)
        {
            //await Db.SaveChangesAsync();
            //var AppUsr = Id;

            ApplicationUser user = await userManager.FindByNameAsync(model.userName);

            ApplicationRoles Role = RoleManager.FindByNameAsync(model.Roles).Result;
            if (Role != null)
            {
                //First Check If User is Already In role
                var CheckUserIsInRole = userManager.IsInRoleAsync(user, Role.Name).Result;
                if (CheckUserIsInRole == false)
                {
                    var getUser = Db.Users.Where(i => i.UserName == model.userName).FirstOrDefault();
                    var checkUserHasRole = Db.UserRoles.Where(i => i.UserId == getUser.Id).FirstOrDefault();
                    if (checkUserHasRole.RoleId != null)
                    {
                        var r = Db.Roles.Where(i => i.Id == checkUserHasRole.RoleId).FirstOrDefault();
                        // await userManager.RemoveFromRoleAsync(user, r.Name);
                        var roles = await userManager.GetRolesAsync(user);
                        await userManager.RemoveFromRolesAsync(user, roles.ToArray());
                        // await UserManager.RemoveFromRolesAsync(user, roles.ToArray());
                        await userManager.AddToRoleAsync(user, Role.Name);
                        TempData["Message"] = "  Role Assigned Successfully";
                    }
                    else
                    {
                        await userManager.AddToRoleAsync(user, Role.Name);
                        TempData["Message"] = "  Role Assigned Successfully";
                    }
                }
            }
            return RedirectToAction("AddUser");
        }

        public async Task<IActionResult> _DisableUser(string Id)
        {
            await Db.SaveChangesAsync();
            return View("AddUser");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {

            return PartialView("_ChangePassword");

            // return PartialView("ChangePassword");
        }

        [HttpPost]
        public IActionResult ChangePassword(PasswordResetViewModel model)
        {
            var userName = User.Identity.Name;
            ApplicationUser user = userManager.FindByNameAsync(userName).Result;
           // var code = userManager.GeneratePasswordResetTokenAsync(user);


            var CheckPassword = userManager.CheckPasswordAsync(user, model.OldPassword);
            if (CheckPassword.Result == true)
            {
                var CreatePassword = userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword).Result;

                if (CreatePassword.Succeeded)
                {
                    TempData["Message"] = "  Password Change Successfully";
                }

            } else
            {
                TempData["ErrorMessage"] = "  Check Old password. Old Password do not match";
            }



            return View("~/Views/Dashboard/index.cshtml");
        }

        //  [HttpPost]
        public async Task<IActionResult> ChangePasswordAdmin(string Id)
        {

            var user = await userManager.FindByIdAsync(Id);
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, token, "Password1");

            TempData["Message"] = "  User Password Set to Default";
            return View("AddUser");
        }


        public async Task<IActionResult>ManagerUserClaims(string Id)
        {
            ViewBag.UserID = Id;
            var user = await userManager.FindByIdAsync(Id);
            if(user==null)
            {
                ViewBag.ErrorMessage = $"User with Id={Id}cannot be found";
                return View("NotFound");
            }
            var existingUserClaims = await userManager.GetClaimsAsync(user);
            var model = new UserClaimsViewModel
            {
                UserId = Id
            };

            foreach (Claim claim in ClaimStore.AllClaims)
            {
                UserClaim userClaim = new UserClaim
                {
                    ClaimType = claim.Type
                };

                if(existingUserClaims.Any(c=>c.Type==claim.Type))
                {
                    userClaim.IsSelected = true;
                }
                model.Claims.Add(userClaim);
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ManagerUserClaims(UserClaimsViewModel model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
          
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id = {model.UserId} cannot be found";
                return View("NotFound");
            }

            // Get all the user existing claims and delete them
            var claims = await userManager.GetClaimsAsync(user);
            var result = await userManager.RemoveClaimsAsync(user, claims);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Cannot remove user existing claims");
                return View(model);
            }

            // Add all the claims that are selected on the UI
            result = await userManager.AddClaimsAsync(user,
                model.Claims.Where(c => c.IsSelected).Select(c => new Claim(c.ClaimType, c.ClaimType)));

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Cannot add selected claims to user");
                return View(model);
            }

            return RedirectToAction("AddUser", new { Id = model.UserId });

        }


    }
}
