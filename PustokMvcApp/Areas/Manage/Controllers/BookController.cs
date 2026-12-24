using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.ViewModels;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Controllers;

public class BookController(AppDbContext dbContext, UserManager<AppUser> userManager) : Controller
{
    public IActionResult Details(Guid id)
    {
        var book = dbContext.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Include(x => x.BookTags)
            .ThenInclude(x => x.Tag)
            .FirstOrDefault(b => b.Id == id);

        if (book is null)
            return NotFound();

        var relatedBooks = dbContext.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Where(b => b.AuthorId == book.AuthorId && b.Id != book.Id)
            .Take(4)
            .ToList();

        BookVm bookVm = new()
        {
            Book = book,
            RelatedBooks = relatedBooks
        };

        return View(bookVm);
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var book = await dbContext.Books
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .Include(b => b.BookTags!)
                .ThenInclude(bt => bt.Tag)
            .Include(b => b.BookComments!)
                .ThenInclude(bc => bc.AppUser)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book is null)
            return NotFound();

        var relatedBooks = await dbContext.Books
            .Include(b => b.Author)
            .Where(b => b.Id != id)
            .Take(8)
            .ToListAsync();

        var vm = new BookDetailVm
        {
            Book = book,
            RelatedBooks = relatedBooks
        };

        return View(vm);
    }

    public IActionResult BookModal(Guid id)
    {
        var book = dbContext.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Include(x => x.BookTags)
            .ThenInclude(x => x.Tag)
            .FirstOrDefault(b => b.Id == id);
        if (book is null) return NotFound();
        return PartialView("_BookModalPartial", book);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Guid bookId, int rate, string text)
    {
        if (rate < 1 || rate > 5) rate = 5;

        if (string.IsNullOrWhiteSpace(text))
        {
            TempData["CommentError"] = "Rəy mətni boş ola bilməz.";
            return RedirectToAction(nameof(Detail), new { id = bookId });
        }

        var bookExists = await dbContext.Books.AnyAsync(b => b.Id == bookId);
        if (!bookExists) return NotFound();

        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var comment = new BookComment
        {
            BookId = bookId,
            AppUserId = user.Id,
            Rate = rate,
            Text = text.Trim(),
            Status = CommentStatus.Pending,
            CreatedAt = DateTime.Now
        };

        await dbContext.BookComments.AddAsync(comment);
        await dbContext.SaveChangesAsync();

        TempData["CommentSuccess"] = "Rəyiniz göndərildi və təsdiq gözləyir.";
        return RedirectToAction(nameof(Detail), new { id = bookId });
    }
}