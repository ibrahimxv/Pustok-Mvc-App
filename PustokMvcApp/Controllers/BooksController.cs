using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
public class BookController(AppDbContext _context, IWebHostEnvironment _env) : Controller
{
    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .Include(b => b.Author)
            .ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Detail(Guid id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return NotFound();
        return PartialView("_BookDetailModal", book);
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

        book.MainImageUrl = await SaveFileAsync(mainImageFile!);
        if (hoverImageFile != null)
        {
            book.HoverImageUrl = await SaveFileAsync(hoverImageFile);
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
            DeleteFile(existBook.MainImageUrl);
            existBook.MainImageUrl = await SaveFileAsync(mainImageFile);
        }

        if (hoverImageFile != null)
        {
            DeleteFile(existBook.HoverImageUrl);
            existBook.HoverImageUrl = await SaveFileAsync(hoverImageFile);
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

        DeleteFile(book.MainImageUrl);
        DeleteFile(book.HoverImageUrl);

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        string uploadDir = Path.Combine(_env.WebRootPath, "image", "products");
        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        string filePath = Path.Combine(uploadDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);
        return fileName;
    }

    private void DeleteFile(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        string cleanName = fileName.Split('/').Last();
        string filePath = Path.Combine(_env.WebRootPath, "image", "products", cleanName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}