using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
public class AuthorController : Controller
{
    private readonly AppDbContext _context;

    public AuthorController(AppDbContext context)
    {
        _context = context;
    }

    // Siyahı (Index)
    public async Task<IActionResult> Index()
    {
        var authors = await _context.Authors
            .Include(a => a.Books)
            .ToListAsync();
        return View(authors);
    }

    // Ətraflı baxış (Detail)
    public async Task<IActionResult> Detail(Guid id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null) return NotFound();
        return PartialView("_AuthorDetailModal", author);
    }

    // Yeni Author yaratmaq (Create - GET)
    public IActionResult Create()
    {
        return View();
    }

    // Yeni Author yaratmaq (Create - POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author author)
    {
        if (!ModelState.IsValid) return View(author);

        await _context.Authors.AddAsync(author);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Yeniləmək (Update - GET)
    public async Task<IActionResult> Update(Guid id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return NotFound();
        return View(author);
    }

    // Yeniləmək (Update - POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Guid id, Author author)
    {
        if (id != author.Id) return BadRequest();
        if (!ModelState.IsValid) return View(author);

        var existAuthor = await _context.Authors.FindAsync(id);
        if (existAuthor == null) return NotFound();

        existAuthor.FullName = author.FullName;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Silmək (Delete)
    public async Task<IActionResult> Delete(Guid id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null) return NotFound();

        if (author.Books.Any())
        {
            TempData["Error"] = $"'{author.FullName}' adlı müəllifin {author.Books.Count} kitabı olduğu üçün silinə bilməz! Əvvəlcə ona aid kitabları silin və ya başqa müəllifə yönləndirin.";
            return RedirectToAction(nameof(Index));
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}