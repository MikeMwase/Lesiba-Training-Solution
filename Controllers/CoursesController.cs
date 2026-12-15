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
    private async Task LoadFormDataAsync(int? selected = null)
    {
        var categories = await db.CourseCategories.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selected);
        ViewBag.NoCategories = categories.Count == 0;
    }

    public async Task<IActionResult> Index() =>
        View(await db.Courses.AsNoTracking().Include(x => x.Category).Include(x => x.Assessors).OrderBy(x => x.Title).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var course = await db.Courses.AsNoTracking().Include(x => x.Category).Include(x => x.Assessors).Include(x => x.Modules).FirstOrDefaultAsync(x => x.Id == id);
        return course is null ? NotFound() : View(course);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await db.Courses.AsNoTracking().Include(x => x.Category).Include(x => x.StudentEnrollments).FirstOrDefaultAsync(x => x.Id == id);
        return course is null ? NotFound() : View(course);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await db.Courses.Include(x => x.Assessors).Include(x => x.StudentEnrollments).Include(x => x.Modules).FirstOrDefaultAsync(x => x.Id == id);
        if (course is null) return NotFound();
        if (course.StudentEnrollments.Count > 0 || await db.Learners.AnyAsync(x => x.CourseId == id))
        {
            TempData["Error"] = "This programme is linked to learner records. Deactivate it instead.";
            return RedirectToAction(nameof(Index));
        }

        course.Assessors.Clear();
        db.Courses.Remove(course);
        await db.SaveChangesAsync();
        TempData["Success"] = "Programme deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Create()
    {
        await LoadFormDataAsync();
        return View(new Course());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course model)
    {
        if (!await db.CourseCategories.AnyAsync(x => x.Id == model.CourseCategoryId))
            ModelState.AddModelError(nameof(model.CourseCategoryId), "Choose a valid programme category.");

        if (await db.Courses.AnyAsync(x => x.ProgrammeCode == model.ProgrammeCode))
            ModelState.AddModelError(nameof(model.ProgrammeCode), "A programme with this code already exists.");

        if (model.SaqaId.HasValue && await db.Courses.AnyAsync(x => x.SaqaId == model.SaqaId))
            ModelState.AddModelError(nameof(model.SaqaId), "A programme with this SAQA ID already exists.");

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model.CourseCategoryId);
            return View(model);
        }

        model.ProgrammeCode = model.ProgrammeCode.Trim().ToUpperInvariant();
        db.Courses.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Programme saved successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.Courses.FindAsync(id);
        if (model is null) return NotFound();
        await LoadFormDataAsync(model.CourseCategoryId);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course model)
    {
        if (id != model.Id) return BadRequest();
        if (!await db.CourseCategories.AnyAsync(x => x.Id == model.CourseCategoryId))
            ModelState.AddModelError(nameof(model.CourseCategoryId), "Choose a valid programme category.");

        if (await db.Courses.AnyAsync(x => x.ProgrammeCode == model.ProgrammeCode && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.ProgrammeCode), "Another programme already uses this code.");

        if (model.SaqaId.HasValue && await db.Courses.AnyAsync(x => x.SaqaId == model.SaqaId && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.SaqaId), "Another programme already uses this SAQA ID.");

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model.CourseCategoryId);
            return View(model);
        }

        model.ProgrammeCode = model.ProgrammeCode.Trim().ToUpperInvariant();
        db.Entry(model).State = EntityState.Modified;
        await db.SaveChangesAsync();
        TempData["Success"] = "Programme changes saved successfully.";
        return RedirectToAction(nameof(Index));
    }
}