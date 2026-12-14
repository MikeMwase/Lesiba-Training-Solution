using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager,Learner Administrator,Assessor")]
public class AssessorsController(LesibaDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Assessors.AsNoTracking().Include(x => x.Courses).OrderBy(x => x.LastName).ToListAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
        return View(new Assessor());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Assessor model, int[] courseIds)
    {
        if (!ModelState.IsValid)\n        {\n            ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();\n            return View(model);\n        }
        if (await db.Assessors.AnyAsync(x => x.RegistrationNumber == model.RegistrationNumber))
        {
            ModelState.AddModelError(nameof(model.RegistrationNumber), "That assessor registration number already exists.");
            ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
            ViewBag.SelectedCourseIds = courseIds;
            return View(model);
        }
        model.Courses = await db.Courses.Where(x => courseIds.Contains(x.Id)).ToListAsync();
        db.Assessors.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.Assessors.Include(x => x.Courses).FirstOrDefaultAsync(x => x.Id == id);
        if (model is null) return NotFound();
        ViewBag.SelectedCourseIds = model.Courses.Select(x => x.Id).ToArray();\n        ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Assessor model, int[] courseIds)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
            ViewBag.SelectedCourseIds = courseIds;
            return View(model);
        }
        var existing = await db.Assessors.Include(x => x.Courses).FirstOrDefaultAsync(x => x.Id == id);
        if (existing is null) return NotFound();
        if (await db.Assessors.AnyAsync(x => x.Id != id && x.RegistrationNumber == model.RegistrationNumber))
        {
            ModelState.AddModelError(nameof(model.RegistrationNumber), "That assessor registration number already exists.");
            return View(model);
        }
        existing.FirstName = model.FirstName; existing.LastName = model.LastName;
        existing.RegistrationNumber = model.RegistrationNumber; existing.ContactNumber = model.ContactNumber;
        existing.EmailAddress = model.EmailAddress;
        existing.Courses = await db.Courses.Where(x => courseIds.Contains(x.Id)).ToListAsync();
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}