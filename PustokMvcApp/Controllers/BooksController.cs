using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.ViewModels;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using Microsoft.Identity.Client;

namespace PustokMvcApp.Controllers;

public class BooksController(AppDbContext dbContext) : Controller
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

    public IActionResult BookModal (Guid id)
    {
        //throw new Exception("Modal opened.");
        var book = dbContext.Books
            .Include(x => x.Author)
            .Include(x => x.BookImages)
            .Include(x => x.BookTags)
            .ThenInclude(x => x.Tag)
            .FirstOrDefault(b => b.Id == id);
        if (book is null) return NotFound();
        return PartialView("_BookModalPartial", book);

    }
}
