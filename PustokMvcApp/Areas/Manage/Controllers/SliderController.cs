using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
public class SliderController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public SliderController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var sliders = await _context.Sliders.OrderBy(s => s.Order).ToListAsync();
        return View(sliders);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Slider slider, IFormFile? imageFile)
    {
        if (imageFile == null)
        {
            ModelState.AddModelError("ImageUrl", "Şəkil seçilməlidir.");
        }

        if (!ModelState.IsValid) return View(slider);

        slider.ImageUrl = await SaveFileAsync(imageFile!, "bg-images");

        await _context.Sliders.AddAsync(slider);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var slider = await _context.Sliders.FindAsync(id);
        if (slider == null) return NotFound();
        return View(slider);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Slider slider, IFormFile? imageFile)
    {
        if (id != slider.Id) return BadRequest();
        if (!ModelState.IsValid) return View(slider);

        var existSlider = await _context.Sliders.FindAsync(id);
        if (existSlider == null) return NotFound();

        if (imageFile != null)
        {
            DeleteFile(existSlider.ImageUrl, "bg-images");
            existSlider.ImageUrl = await SaveFileAsync(imageFile, "bg-images");
        }

        existSlider.Title = slider.Title;
        existSlider.Description = slider.Description;
        existSlider.ButtonText = slider.ButtonText;
        existSlider.ButtonUrl = slider.ButtonUrl;
        existSlider.Order = slider.Order;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var slider = await _context.Sliders.FindAsync(id);
        if (slider == null) return NotFound();

        DeleteFile(slider.ImageUrl, "bg-images");
        _context.Sliders.Remove(slider);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        string uploadDir = Path.Combine(_env.WebRootPath, "image", folder);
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
        string cleanFileName = fileName.Split('/').Last();
        string filePath = Path.Combine(_env.WebRootPath, "image", folder, cleanFileName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}