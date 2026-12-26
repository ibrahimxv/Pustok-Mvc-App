using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction(nameof(Login));

        var orders = await context.Orders
            .Include(o => o.OrderItems!)
                .ThenInclude(oi => oi.Book)
            .Where(o => o.AppUserId == user.Id)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var vm = new UserProfileVm
        {
            FullName = user.FullName,
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            Orders = orders
        };
        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(UserProfileVm vm)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction(nameof(Login));

        if (!ModelState.IsValid)
            return View(vm);

        user.FullName = vm.FullName;
        user.UserName = vm.UserName;
        user.Email = vm.Email;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
                ModelState.AddModelError("", error.Description);
            return View(vm);
        }

        if (!string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            if (string.IsNullOrWhiteSpace(vm.CurrentPassword))
            {
                ModelState.AddModelError("CurrentPassword", "Mövcud şifrəni daxil edin.");
                return View(vm);
            }

            var passwordResult = await userManager.ChangePasswordAsync(user, vm.CurrentPassword, vm.NewPassword);
            if (!passwordResult.Succeeded)
            {
                foreach (var error in passwordResult.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(vm);
            }
        }

        await signInManager.RefreshSignInAsync(user);
        TempData["ProfileSuccess"] = "Profil məlumatları yeniləndi.";
        return RedirectToAction(nameof(Profile));
    }
}
