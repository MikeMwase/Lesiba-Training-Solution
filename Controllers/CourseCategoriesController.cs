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