using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.Services;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Controllers;

[Authorize]
public class OrderController(
    AppDbContext context,
    UserManager<AppUser> userManager,
    BasketService basketService) : Controller
{
    public async Task<IActionResult> Checkout()
    {
        var basket = await basketService.GetBasketAsync();
        if (!basket.Items.Any())
            return RedirectToAction("Index", "Basket");

        var user = await userManager.GetUserAsync(User);
        var vm = new CheckoutVm
        {
            FullName = user?.FullName ?? "",
            Email = user?.Email ?? "",
            Basket = basket
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutVm vm)
    {
        var basket = await basketService.GetBasketAsync();
        vm.Basket = basket;

        if (!basket.Items.Any())
            return RedirectToAction("Index", "Basket");

        if (!ModelState.IsValid)
            return View(vm);

        var user = await userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var order = new Order
        {
            AppUserId = user.Id,
            FullName = vm.FullName,
            Email = vm.Email,
            Phone = vm.Phone,
            Address = vm.Address,
            Note = vm.Note,
            TotalPrice = basket.TotalPrice,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.Now,
            OrderItems = basket.Items.Select(i => new OrderItem
            {
                BookId = i.BookId,
                Count = i.Count,
                Price = i.Price
            }).ToList()
        };

        await context.Orders.AddAsync(order);

        var dbBasketItems = await context.BasketItems
            .Where(b => b.AppUserId == user.Id)
            .ToListAsync();
        if (dbBasketItems.Any())
            context.BasketItems.RemoveRange(dbBasketItems);

        await context.SaveChangesAsync();

        TempData["OrderSuccess"] = "Sifarişiniz uğurla qəbul edildi!";
        return RedirectToAction("Profile", "Account");
    }
}

