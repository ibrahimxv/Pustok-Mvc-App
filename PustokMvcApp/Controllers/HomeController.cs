using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;
using System.Diagnostics;

namespace PustokMvcApp.Controllers
{
    public class HomeController(AppDbContext dbContext) : Controller
    {
        public IActionResult Index()
        {
            HomeVm homeVm = new HomeVm
            {
                Sliders = dbContext.Sliders.ToList(),

                FeaturedBooks = dbContext.Books
                .Include(x => x.Author)
                .Where(x => x.IsFeatured).ToList(),

                NewBooks = dbContext.Books
                .Include(x => x.Author)
                .Where(x => x.IsNew).ToList(),

                DiscountedBooks = dbContext.Books
                .Include(x => x.Author)
                .Where(x => x.DiscountPercent > 0).ToList(),
            };
            return View(homeVm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> BookModal(Guid id)
        {
            var book = await dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.BookImages)
                .Include(b => b.BookTags!)
                    .ThenInclude(bt => bt.Tag)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book is null)
                return NotFound();

            return PartialView("_BookQuickViewPartial", book);
        }
    }
}
