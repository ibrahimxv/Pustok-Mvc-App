using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;

namespace PustokMvcApp.Areas.Manage.Controllers;

[Area("Manage")]
[Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
public class SettingController(AppDbContext context, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index()
    {
        var settings = await context.Settings.ToListAsync();
        return View(settings);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Setting setting, IFormFile? imageFile)
    {
        if (imageFile != null)
        {
            ModelState.Remove(nameof(setting.Value));
        }

        if (!ModelState.IsValid)
            return View(setting);

        if (await context.Settings.AnyAsync(s => s.Key == setting.Key))
        {
            ModelState.AddModelError("Key", "This key already exists.");
            return View(setting);
        }

        if (imageFile != null)
        {
            setting.Value = await SaveFileAsync(imageFile);
        }

        await context.Settings.AddAsync(setting);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        var setting = await context.Settings.FindAsync(id);
        if (setting == null) return NotFound();

        return View(setting);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, Setting setting, IFormFile? imageFile)
    {
        if (id != setting.Key) return BadRequest();

        if (imageFile != null)
        {
            ModelState.Remove(nameof(setting.Value));
        }

        if (!ModelState.IsValid) return View(setting);

        var existSetting = await context.Settings.FindAsync(id);
        if (existSetting == null) return NotFound();

        if (imageFile != null)
        {
            DeleteFile(existSetting.Value);
            existSetting.Value = await SaveFileAsync(imageFile);
        }
        else
        {
            existSetting.Value = setting.Value;
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();

        var setting = await context.Settings.FindAsync(id);
        if (setting == null) return NotFound();

        if (setting.Key.Contains("Logo", StringComparison.OrdinalIgnoreCase))
        {
            DeleteFile(setting.Value);
        }

        context.Settings.Remove(setting);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        string uploadDir = Path.Combine(env.WebRootPath, "image");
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
        string cleanFileName = fileName.Split('/').Last();
        string filePath = Path.Combine(env.WebRootPath, "image", cleanFileName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}
