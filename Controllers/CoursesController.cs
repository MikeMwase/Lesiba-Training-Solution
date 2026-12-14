using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager,Learner Administrator,Assessor")]
public class CoursesController(LesibaDbContext db) : Controller
{
    private async Task LoadCategories(int? selected = null)
    {
        ViewBag.Categories = new SelectList(await db.CourseCategories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(), "Id", "Name", selected);
    }

    public async Task<IActionResult> Index() =>
        View(await db.Courses.AsNoTracking().Include(x => x.Category).Include(x => x.Assessors).OrderBy(x => x.Title).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        ViewBag.NoCategories = !await db.CourseCategories.AnyAsync();
        return View(new Course());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course model)
    {
        if (!await db.CourseCategories.AnyAsync(x => x.Id == model.CourseCategoryId))
            ModelState.AddModelError(nameof(model.CourseCategoryId), "Select a valid course category.");
        if (!ModelState.IsValid) { await LoadCategories(model.CourseCategoryId); return View(model); }
        db.Courses.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.Courses.FindAsync(id);
        if (model is null) return NotFound();
        await LoadCategories(model.CourseCategoryId);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course model)
    {
        if (id != model.Id) return BadRequest();
        if (!await db.CourseCategories.AnyAsync(x => x.Id == model.CourseCategoryId))
            ModelState.AddModelError(nameof(model.CourseCategoryId), "Select a valid course category.");
        if (!ModelState.IsValid) { await LoadCategories(model.CourseCategoryId); return View(model); }
        db.Entry(model).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}