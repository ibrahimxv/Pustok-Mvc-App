using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
public class CommentController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var comments = await context.BookComments
            .Include(c => c.Book)
            .Include(c => c.AppUser)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(comments);
    }

    public async Task<IActionResult> Approve(Guid id)
    {
        var comment = await context.BookComments.FindAsync(id);
        if (comment == null) return NotFound();

        comment.Status = CommentStatus.Approved;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Reject(Guid id)
    {
        var comment = await context.BookComments.FindAsync(id);
        if (comment == null) return NotFound();

        comment.Status = CommentStatus.Rejected;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id)
    {
        var comment = await context.BookComments.FindAsync(id);
        if (comment == null) return NotFound();

        context.BookComments.Remove(comment);
        await context.SaveChangesAsync();
        return Ok();
    }
}

