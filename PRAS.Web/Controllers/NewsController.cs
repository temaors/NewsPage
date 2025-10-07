using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRAS.Web.Data;
using PRAS.Web.Models;

namespace PRAS.Web.Controllers;

[Authorize]
public class NewsController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;

    public NewsController(ApplicationDbContext dbContext, IWebHostEnvironment environment)
    {
        _dbContext = dbContext;
        _environment = environment;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
    {
        var query = _dbContext.News
            .OrderByDescending(n => n.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewData["Total"] = total;
        ViewData["Page"] = page;
        ViewData["PageSize"] = pageSize;
        return View(items);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Load(int page = 1, int pageSize = 10)
    {
        var query = _dbContext.News
            .OrderByDescending(n => n.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var hasMore = page * pageSize < total;
        Response.Headers["X-Has-More"] = hasMore ? "true" : "false";
        return PartialView("_NewsListItems", items);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var news = await _dbContext.News.FindAsync(id);
        if (news == null) return NotFound();
        return View(news);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new News());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(News model, IFormFile? image)
    {
        if (image == null || image.Length == 0)
        {
            ModelState.AddModelError("image", "Image is required.");
        }
        if (!ModelState.IsValid) return View(model);

        if (image != null && image.Length > 0)
        {
            model.ImagePath = await SaveImageAsync(image);
        }

        model.CreatedAt = DateTime.UtcNow;
        _dbContext.News.Add(model);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var news = await _dbContext.News.FindAsync(id);
        if (news == null) return NotFound();
        return View(news);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, News model, IFormFile? image)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _dbContext.News.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Title = model.Title;
        existing.Subtitle = model.Subtitle;
        existing.Body = model.Body;

        if (image != null && image.Length > 0)
        {
            existing.ImagePath = await SaveImageAsync(image);
        }
        else if (string.IsNullOrEmpty(existing.ImagePath))
        {
            ModelState.AddModelError("image", "Image is required.");
            return View(model);
        }

        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var news = await _dbContext.News.FindAsync(id);
        if (news == null) return NotFound();
        return View(news);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var news = await _dbContext.News.FindAsync(id);
        if (news == null) return NotFound();
        _dbContext.News.Remove(news);
        await _dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(image.FileName);
        var filePath = Path.Combine(uploadsFolder, fileName);
        using (var stream = System.IO.File.Create(filePath))
        {
            await image.CopyToAsync(stream);
        }
        return $"/uploads/{fileName}";
    }
}


