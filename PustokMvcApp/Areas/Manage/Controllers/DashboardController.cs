using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class DashboardController(AppDbContext context, UserManager<AppUser> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardVm
            {
                BooksCount = await context.Books.CountAsync(),
                AuthorsCount = await context.Authors.CountAsync(),
                SlidersCount = await context.Sliders.CountAsync(),
                TagsCount = await context.Tags.CountAsync(),
                UsersCount = await userManager.Users.CountAsync(),
                InStockBooksCount = await context.Books.CountAsync(b => b.InStock),
                FeaturedBooksCount = await context.Books.CountAsync(b => b.IsFeatured),
                NewBooksCount = await context.Books.CountAsync(b => b.IsNew),
                RecentBooks = await context.Books
                    .Include(b => b.Author)
                    .Take(10)
                    .ToListAsync(),
                Authors = await context.Authors
                    .Include(a => a.Books)
                    .OrderByDescending(a => a.Books.Count)
                    .Take(6)
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}
