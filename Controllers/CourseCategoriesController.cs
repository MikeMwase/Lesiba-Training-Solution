using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager")]
public class CourseCategoriesController(LesibaDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.CourseCategories.AsNoTracking().Include(x => x.Courses).OrderBy(x => x.Name).ToListAsync());

    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.CourseCategories.FindAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseCategory model)
    {
        if (id != model.Id) return BadRequest();
        if (await db.CourseCategories.AnyAsync(x => x.Id != id && x.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "This category already exists.");
        if (!ModelState.IsValid) return View(model);

        var category = await db.CourseCategories.FindAsync(id);
        if (category is null) return NotFound();
        category.Name = model.Name;
        await db.SaveChangesAsync();
        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.CourseCategories.AsNoTracking().Include(x => x.Courses)
            .FirstOrDefaultAsync(x => x.Id == id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await db.CourseCategories.Include(x => x.Courses)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (category is null) return NotFound();
        if (category.Courses.Count > 0)
        {
            TempData["Error"] = "This category is assigned to courses and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }
        db.CourseCategories.Remove(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Create() => View(new CourseCategory());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseCategory model)
    {
        if (await db.CourseCategories.AnyAsync(x => x.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "This category already exists.");
        if (!ModelState.IsValid) return View(model);
        db.CourseCategories.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}