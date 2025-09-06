using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Fire_Protection_Readiness.Models;
using FireProtectionReadiness.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Fire_Protection_Readiness.Controllers
{
    public class SettingController : Controller
    {
        private UserManager<ApplicationUser> userManager;
        private IPasswordHasher<ApplicationUser> passwordHasher;
        private IPasswordValidator<ApplicationUser> passwordValidator;
        private IUserValidator<ApplicationUser> userValidator;

        private RoleManager<IdentityRole> roleManager;

        public SettingController(UserManager<ApplicationUser> usrMgr, IPasswordHasher<ApplicationUser> passwordHash, IPasswordValidator<ApplicationUser> passwordVal, IUserValidator<ApplicationUser> userValid, RoleManager<IdentityRole> roleMgr)
        {
            userManager = usrMgr;
            passwordHasher = passwordHash;
            passwordValidator = passwordVal;
            userValidator = userValid;
            roleManager = roleMgr;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Human()
        {
            return View();
        }

        public IActionResult HumanReadinessLevel()
        {
            return View();
        }
        [Authorize]
        public IActionResult Equipment()
        {
            return View();
        }
        [Authorize]
        public IActionResult EquipmentList()
		{
			return View();
		}
        [Authorize]
        public IActionResult UserBase()
        {
            return View(userManager.Users);
        }
        [Authorize]
        public IActionResult RoleBase()
        {
            return View(roleManager.Roles);
        }
        [Authorize]
        public IActionResult CreateRole()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([System.ComponentModel.DataAnnotations.Required]string name)
        {
            if (ModelState.IsValid)
            {
                IdentityResult result = await roleManager.CreateAsync(new IdentityRole(name));
                if (result.Succeeded)
                    return RedirectToAction("RoleBase");
                else
                    Errors(result);
            }
            return View(name);
        }
        void Errors(IdentityResult result)
        {
            foreach (IdentityError error in result.Errors)
                ModelState.AddModelError("", error.Description);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRole(string id)
        {
            IdentityRole role = await roleManager.FindByIdAsync(id);
            if (role != null)
            {
                IdentityResult result = await roleManager.DeleteAsync(role);
                if (result.Succeeded)
                    return RedirectToAction("RoleBase");
                else
                    Errors(result);
            }
            else
                ModelState.AddModelError("", "No role found");
            return View("RoleBase", roleManager.Roles);
        }

        public async Task<IActionResult> UpdateRole(string id)
        {
            IdentityRole role = await roleManager.FindByIdAsync(id);
            List<ApplicationUser> members = new List<ApplicationUser>();
            List<ApplicationUser> nonMembers = new List<ApplicationUser>();
            foreach (ApplicationUser user in userManager.Users)
            {
                var list = await userManager.IsInRoleAsync(user, role.Name) ? members : nonMembers;
                list.Add(user);
            }
            return View(new RoleEdit
            {
                Role = role,
                Members = members,
                NonMembers = nonMembers
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRole(RoleModification model)
        {
            IdentityResult result;
            if (ModelState.IsValid)
            {
                foreach (string userId in model.AddIds ?? new string[] { })
                {
                    ApplicationUser user = await userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        result = await userManager.AddToRoleAsync(user, model.RoleName);
                        if (!result.Succeeded)
                            Errors(result);
                    }
                }
                foreach (string userId in model.DeleteIds ?? new string[] { })
                {
                    ApplicationUser user = await userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        result = await userManager.RemoveFromRoleAsync(user, model.RoleName);
                        if (!result.Succeeded)
                            Errors(result);
                    }
                }
            }

            if (ModelState.IsValid)
                return RedirectToAction(nameof(RoleBase));
            else
                return await UpdateRole(model.RoleId);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            if (user != null)
            {
                IdentityResult result = await userManager.DeleteAsync(user);
                if (result.Succeeded)
                    return RedirectToAction("UserBase");
                else
                    Errors(result);
            }
            else
            {
                ModelState.AddModelError("", "User Not Found");
            }
            return View("Index", userManager.Users);
        }

        public async Task<IActionResult> UpdateUser(string id)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            if (user != null)
                return View(user);
            else
                return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateUser(string id, string email, string password, int age, string country, string salary)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            if (user != null)
            {
				IdentityResult validEmail = null;
                if (!string.IsNullOrEmpty(email))
                {
                    validEmail = await userValidator.ValidateAsync(userManager, user);
                    if (validEmail.Succeeded)
                        user.Email = email;
                    else
                        Errors(validEmail);
                }
                else
                    ModelState.AddModelError("", "Email cannot be empty");

                IdentityResult validPass = null;
                if (!string.IsNullOrEmpty(password))
                {
                    validPass = await passwordValidator.ValidateAsync(userManager, user, password);
                    if (validPass.Succeeded)
                        user.PasswordHash = passwordHasher.HashPassword(user, password);
                    else
                        Errors(validPass);
                }
                else
                    ModelState.AddModelError("", "Password cannot be empty");

                

                if (validEmail != null && validPass != null && validEmail.Succeeded && validPass.Succeeded)
                {
                    IdentityResult result = await userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    { 
                        return RedirectToAction("UserBase");
                    }
                    else
                    {
                        Errors(result);
                    }
                }
            }
            else
                ModelState.AddModelError("", "User Not Found");

            return RedirectToAction("UserBase"); ;
        }
        [Authorize]
        public IActionResult Part()
		{
			return View();
		}
        [Authorize]
        public IActionResult Location()
		{
			return View();
		}
        [Authorize]
        public IActionResult SCEDetail()
        {
            return View();
        }
        [Authorize]
        public IActionResult SCEList()
        {
            return View();
        }
        [Authorize]
        public IActionResult SCEPart()
        {
            return View();
        }
        [Authorize]
        public IActionResult UserCategory()
        {
            return View();
        }
    }
}