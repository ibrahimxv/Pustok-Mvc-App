using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Services;

namespace PustokMvcApp.Controllers;

public class BasketController(AppDbContext context, BasketService basketService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var basket = await basketService.GetBasketAsync();
        return View(basket);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Guid id, int count = 1)
    {
        var exists = await context.Books.AnyAsync(b => b.Id == id);
        if (!exists) return NotFound();

        await basketService.AddAsync(id, count);
        var basket = await basketService.GetBasketAsync();
        return PartialView("_BasketPartial", basket);
    }

    [HttpPost]
    public async Task<IActionResult> Remove(Guid id)
    {
        await basketService.RemoveAsync(id);
        var basket = await basketService.GetBasketAsync();
        return PartialView("_BasketPartial", basket);
    }

    public async Task<IActionResult> HeaderPartial()
    {
        var basket = await basketService.GetBasketAsync();
        return PartialView("_BasketPartial", basket);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCount(Guid id, int count)
    {
        await basketService.UpdateCountAsync(id, count);
        var basket = await basketService.GetBasketAsync();
        return Json(new
        {
            totalCount = basket.TotalCount,
            totalPrice = basket.TotalPrice.ToString("0.00"),
            item = basket.Items.FirstOrDefault(i => i.BookId == id)
        });
    }
}
