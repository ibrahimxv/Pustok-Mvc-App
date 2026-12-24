using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PustokMvcApp.Areas.Manage.Dtos.AdminDtos;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    [Authorize(AuthenticationSchemes = "AdminScheme")]
    public class AccountController
        (RoleManager<IdentityRole> roleManager,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager
            ) : Controller
    {
        //private readonly RoleManager<IdentityRole> _roleManager;
        //private readonly UserManager<AppUser> _userManager;
        //public AccountController
        //    (RoleManager<IdentityRole> roleManager,
        //    UserManager<AppUser> userManager
        //    )
        //{
        //    _roleManager = roleManager;
        //    userManager = _userManager;
        //}

        public IActionResult Index()
        {
            return RedirectToAction(nameof(Profile));
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View("AdminLogin");
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginDto loginDto, string? ReturnUrl)
        {
            if (!ModelState.IsValid)
                return View("AdminLogin", loginDto);

            var user = await userManager.FindByNameAsync(loginDto.UserName);
            if (user == null || !await userManager.IsInRoleAsync(user, "Admin"))
            {
                ModelState.AddModelError("", "Username or password is incorrect");
                return View("AdminLogin", loginDto);
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Username or password is incorrect");
                return View("AdminLogin", loginDto);
            }

            var roles = await userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? "")
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(claims, "AdminScheme");
            await HttpContext.SignInAsync("AdminScheme", new ClaimsPrincipal(identity));

            return ReturnUrl is not null ? Redirect(ReturnUrl) : RedirectToAction("Index", "Dashboard", new { area = "Manage" });
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminScheme");
            return RedirectToAction("Login", "Account", new { area = "Manage" });
        }

        public async Task<IActionResult> Profile()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            return View(user);
        }

        public async Task<IActionResult> AddRole()
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("Member"));

            return Content("Roles added");
        }
        public async Task<IActionResult> CreateAdmin()
        {
            AppUser admin = new AppUser
            {
                UserName = "_Admin",
                FullName = "Admin Adminov",
                Email = "admin@example.com"
            };
            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (!result.Succeeded)
            {
                return Json(result.Errors);
            }
            await userManager.AddToRoleAsync(admin, "Admin");
            return Content("Admin Created");
        }
    }
}
