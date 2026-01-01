using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class TagsController : Controller
{
    private readonly IAppDbContext _context;

    public TagsController(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tags = await _context.Tags.Where(t => t.UserId == UserId()).OrderBy(t => t.Name).ToListAsync();
        return View(tags);
    }

    public IActionResult Create() => View(new Tag());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tag model)
    {
        ModelState.Remove(nameof(Tag.UserId));
        if (!ModelState.IsValid) return View(model);
        model.Id = Guid.NewGuid();
        model.UserId = UserId();
        _context.Tags.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tag créé.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId());
        if (tag == null) return NotFound();
        return View(tag);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Tag model)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(Tag.UserId));
        if (!ModelState.IsValid) return View(model);
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId());
        if (tag == null) return NotFound();
        tag.Name = model.Name;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Tag mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId());
        if (tag == null) return NotFound();
        return View(tag);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId());
        if (tag != null)
        {
            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Tag supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
