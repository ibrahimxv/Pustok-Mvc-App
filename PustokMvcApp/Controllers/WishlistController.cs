using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Services;

namespace PustokMvcApp.Controllers;

[Authorize]
public class WishlistController(AppDbContext context, WishlistService wishlistService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var wishlist = await wishlistService.GetWishlistAsync();
        return View(wishlist);
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(Guid id)
    {
        var exists = await context.Books.AnyAsync(b => b.Id == id);
        if (!exists) return NotFound();

        var added = await wishlistService.ToggleAsync(id);
        var wishlist = await wishlistService.GetWishlistAsync();
        return Json(new { added, count = wishlist.TotalCount });
    }

    [HttpPost]
    public async Task<IActionResult> Remove(Guid id)
    {
        await wishlistService.RemoveAsync(id);
        var wishlist = await wishlistService.GetWishlistAsync();
        return Json(new { count = wishlist.TotalCount });
    }
}

