using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
public class OrderController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var orders = await context.Orders
            .Include(o => o.AppUser)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var order = await context.Orders
            .Include(o => o.AppUser)
            .Include(o => o.OrderItems!)
                .ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Accept(Guid id)
    {
        return await UpdateStatus(id, OrderStatus.Accepted);
    }

    public async Task<IActionResult> Reject(Guid id)
    {
        return await UpdateStatus(id, OrderStatus.Rejected);
    }

    public async Task<IActionResult> Deliver(Guid id)
    {
        return await UpdateStatus(id, OrderStatus.Delivered);
    }

    private async Task<IActionResult> UpdateStatus(Guid id, OrderStatus status)
    {
        var order = await context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.Status = status;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

