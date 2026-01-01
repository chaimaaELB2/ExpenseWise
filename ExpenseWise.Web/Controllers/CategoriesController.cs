using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class CategoriesController : Controller
{
    private readonly IAppDbContext _context;

    public CategoriesController(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = UserId();
        var categories = await _context.Categories
            .Include(c => c.ParentCategory)
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync();
        ViewBag.Parents = categories.Where(c => c.ParentCategoryId == null).ToList();
        return View(categories);
    }

    public IActionResult Create()
    {
        ViewBag.Parents = GetParentSelectList();
        return View(new Category { Type = CategoryType.Expense });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model)
    {
        ModelState.Remove(nameof(Category.UserId));
        if (!ModelState.IsValid)
        {
            ViewBag.Parents = GetParentSelectList();
            return View(model);
        }

        model.Id = Guid.NewGuid();
        model.UserId = UserId();
        _context.Categories.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Catégorie créée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId());
        if (category == null) return NotFound();
        ViewBag.Parents = GetParentSelectList(id);
        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Category model)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(Category.UserId));
        if (!ModelState.IsValid)
        {
            ViewBag.Parents = GetParentSelectList(id);
            return View(model);
        }
        var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId());
        if (existing == null) return NotFound();
        existing.Name = model.Name;
        existing.Type = model.Type;
        existing.Color = model.Color;
        existing.Icon = model.Icon;
        existing.ParentCategoryId = model.ParentCategoryId;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Catégorie mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId());
        if (category == null) return NotFound();
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == UserId());
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Catégorie supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private List<SelectListItem> GetParentSelectList(Guid? excludeId = null)
    {
        var userId = UserId();
        return _context.Categories.Where(c => c.UserId == userId && (excludeId == null || c.Id != excludeId))
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
