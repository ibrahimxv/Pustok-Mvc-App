using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
public class BookController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public BookController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .Include(b => b.Author)
            .ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Authors = new SelectList(await _context.Authors.ToListAsync(), "Id", "FullName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book, IFormFile? mainImageFile, IFormFile? hoverImageFile)
    {
        if (mainImageFile == null)
        {
            ModelState.AddModelError("MainImageUrl", "Əsas şəkil seçilməlidir.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Authors = new SelectList(await _context.Authors.ToListAsync(), "Id", "FullName", book.AuthorId);
            return View(book);
        }

        book.MainImageUrl = await SaveFileAsync(mainImageFile!, "books");
        if (hoverImageFile != null)
        {
            book.HoverImageUrl = await SaveFileAsync(hoverImageFile, "books");
        }

        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        ViewBag.Authors = new SelectList(await _context.Authors.ToListAsync(), "Id", "FullName", book.AuthorId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Book book, IFormFile? mainImageFile, IFormFile? hoverImageFile)
    {
        if (id != book.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            ViewBag.Authors = new SelectList(await _context.Authors.ToListAsync(), "Id", "FullName", book.AuthorId);
            return View(book);
        }

        var existBook = await _context.Books.FindAsync(id);
        if (existBook == null) return NotFound();

        if (mainImageFile != null)
        {
            DeleteFile(existBook.MainImageUrl, "books");
            existBook.MainImageUrl = await SaveFileAsync(mainImageFile, "books");
        }

        if (hoverImageFile != null)
        {
            DeleteFile(existBook.HoverImageUrl, "books");
            existBook.HoverImageUrl = await SaveFileAsync(hoverImageFile, "books");
        }

        existBook.Name = book.Name;
        existBook.Description = book.Description;
        existBook.Price = book.Price;
        existBook.DiscountPercent = book.DiscountPercent;
        existBook.Code = book.Code;
        existBook.AuthorId = book.AuthorId;
        existBook.InStock = book.InStock;
        existBook.IsFeatured = book.IsFeatured;
        existBook.IsNew = book.IsNew;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        DeleteFile(book.MainImageUrl, "books");
        DeleteFile(book.HoverImageUrl, "books");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        string uploadDir = Path.Combine(_env.WebRootPath, "uploads", folder);
        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        string filePath = Path.Combine(uploadDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);
        return fileName;
    }

    private void DeleteFile(string? fileName, string folder)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        string filePath = Path.Combine(_env.WebRootPath, "uploads", folder, fileName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}