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

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(UserLoginVm userLoginVm, string? ReturnUrl)
    {
        if (!ModelState.IsValid)
            return View();

        var user = await userManager.FindByNameAsync(userLoginVm.UserNameOrEmail)
            ?? await userManager.FindByEmailAsync(userLoginVm.UserNameOrEmail);

        if (user is null)
        {
            ModelState.AddModelError("", "Username/Email or password is incorrect.");
            return View();
        }

        var result = await signInManager.PasswordSignInAsync(user, userLoginVm.Password, userLoginVm.RememberMe, true);
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("", "Your account is locked out. Please try again later.");
            return View();
        }
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Username/Email or password is incorrect.");
            return View();
        }

        return !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)
            ? Redirect(ReturnUrl)
            : RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
