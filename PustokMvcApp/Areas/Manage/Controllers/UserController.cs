using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
public class UserController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users.ToListAsync();
        var result = new List<AdminUserListVm>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new AdminUserListVm
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                FullName = user.FullName,
                Email = user.Email ?? "",
                Roles = roles.ToList(),
                IsBlocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            });
        }

        return View(result);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new AdminUserCreateVm
        {
            AvailableRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminUserCreateVm vm)
    {
        vm.AvailableRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync();

        if (!ModelState.IsValid)
            return View(vm);

        var user = new AppUser
        {
            FullName = vm.FullName,
            UserName = vm.UserName,
            Email = vm.Email
        };

        var result = await userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(vm);
        }

        if (await roleManager.RoleExistsAsync(vm.Role))
            await userManager.AddToRoleAsync(user, vm.Role);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ChangeRole(string id)
    {
        if (userManager.GetUserId(User) == id)
        {
            TempData["Error"] = "Öz rolunuzu dəyişə bilməzsiniz.";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var vm = new AdminUserRoleVm
        {
            UserId = user.Id,
            UserName = user.UserName,
            SelectedRoles = (await userManager.GetRolesAsync(user)).ToList(),
            AvailableRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(AdminUserRoleVm vm)
    {
        if (userManager.GetUserId(User) == vm.UserId)
        {
            TempData["Error"] = "Öz rolunuzu dəyişə bilməzsiniz.";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.FindByIdAsync(vm.UserId);
        if (user == null) return NotFound();

        var currentRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, currentRoles);

        if (vm.SelectedRoles != null && vm.SelectedRoles.Any())
            await userManager.AddToRolesAsync(user, vm.SelectedRoles);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ToggleBlock(string id)
    {
        if (userManager.GetUserId(User) == id)
        {
            TempData["Error"] = "Öz hesabınızı bloklaya bilməzsiniz.";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        bool isBlocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
        if (isBlocked)
        {
            await userManager.SetLockoutEndDateAsync(user, null);
        }
        else
        {
            await userManager.SetLockoutEnabledAsync(user, true);
            await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ChangePassword(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var vm = new AdminUserChangePasswordVm
        {
            UserId = user.Id,
            UserName = user.UserName
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(AdminUserChangePasswordVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = await userManager.FindByIdAsync(vm.UserId);
        if (user == null) return NotFound();

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, vm.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        if (userManager.GetUserId(User) == id)
            return BadRequest(new { message = "Öz hesabınızı silə bilməzsiniz." });

        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await userManager.DeleteAsync(user);
        return Ok();
    }
}

