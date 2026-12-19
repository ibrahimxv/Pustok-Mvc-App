using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Controllers;

public class AccountController 
    (
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<AppUser> signInManager
    )
    
    : Controller
{
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserRegisterVm userRegisterVm) 
    {
        if (!ModelState.IsValid)
            return View();
        var user = await userManager.FindByNameAsync(userRegisterVm.UserName);
        if (user is not null)
        {
            ModelState.AddModelError("UserName", "This username is already taken.");
            return View();
        }
        user = new AppUser
        {
            UserName = userRegisterVm.UserName,
            FullName = userRegisterVm.FullName,
            Email = userRegisterVm.Email
        };
        var result = await userManager.CreateAsync(user, userRegisterVm.Password);
        if (!result.Succeeded)
        {
            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }
            return View();
        }
        await userManager.AddToRoleAsync(user, "Member");
        return RedirectToAction("Login", "Account");
    }
}
