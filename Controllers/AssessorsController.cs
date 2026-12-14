using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager,Learner Administrator,Assessor")]
public class AssessorsController(LesibaDbContext db, IFileStorageService storage) : Controller
{
    private static readonly string[] AllowedDocumentTypes =
    [
        "Assessor registration certificate",
        "Assessor qualification",
        "Moderator qualification",
        "Curriculum vitae",
        "Identity document",
        "Other"
    ];

    public async Task<IActionResult> Index() =>
        View(await db.Assessors.AsNoTracking()
            .Include(x => x.Courses)
            .Include(x => x.Documents)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var assessor = await db.Assessors
            .AsNoTracking()
            .Include(x => x.Courses)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id);

        return assessor is null ? NotFound() : View(assessor);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCoursesAsync();
        return View(new Assessor());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Assessor model, int[] courseIds)
    {
        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(courseIds);
            return View(model);
        }

        if (await db.Assessors.AnyAsync(x => x.RegistrationNumber == model.RegistrationNumber))
        {
            ModelState.AddModelError(nameof(model.RegistrationNumber), "That assessor registration number already exists.");
            await LoadCoursesAsync(courseIds);
            return View(model);
        }

        model.Courses = await db.Courses.Where(x => courseIds.Contains(x.Id)).ToListAsync();
        db.Assessors.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await db.Assessors.Include(x => x.Courses).FirstOrDefaultAsync(x => x.Id == id);
        if (model is null) return NotFound();

        await LoadCoursesAsync(model.Courses.Select(x => x.Id).ToArray());
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Assessor model, int[] courseIds)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync(courseIds);
            return View(model);
        }

        var existing = await db.Assessors.Include(x => x.Courses).FirstOrDefaultAsync(x => x.Id == id);
        if (existing is null) return NotFound();

        if (await db.Assessors.AnyAsync(x => x.Id != id && x.RegistrationNumber == model.RegistrationNumber))
        {
            ModelState.AddModelError(nameof(model.RegistrationNumber), "That assessor registration number already exists.");
            await LoadCoursesAsync(courseIds);
            return View(model);
        }

        existing.FirstName = model.FirstName;
        existing.LastName = model.LastName;
        existing.RegistrationNumber = model.RegistrationNumber;
        existing.ContactNumber = model.ContactNumber;
        existing.EmailAddress = model.EmailAddress;
        existing.Courses = await db.Courses.Where(x => courseIds.Contains(x.Id)).ToListAsync();

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var assessor = await db.Assessors.AsNoTracking()
            .Include(x => x.Courses)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id);
        return assessor is null ? NotFound() : View(assessor);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var assessor = await db.Assessors
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (assessor is null) return NotFound();

        var paths = assessor.Documents.Select(x => storage.GetPath(x.StoredFileName)).ToList();
        db.Assessors.Remove(assessor);
        await db.SaveChangesAsync();

        foreach (var path in paths)
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

        TempData["Success"] = "Assessor record deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(int id, IFormFile? file, string? documentType)
    {
        var assessor = await db.Assessors.FindAsync(id);
        if (assessor is null) return NotFound();

        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Choose a document to upload.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (string.IsNullOrWhiteSpace(documentType) || !AllowedDocumentTypes.Contains(documentType.Trim(), StringComparer.Ordinal))
        {
            TempData["Error"] = "Select a valid assessor document type.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var saved = await storage.SaveAsync(file);
            db.AssessorDocuments.Add(new AssessorDocument
            {
                AssessorId = id,
                DocumentType = documentType.Trim(),
                OriginalFileName = saved.OriginalFileName,
                StoredFileName = saved.StoredFileName,
                ContentType = saved.ContentType,
                FileSize = saved.Length,
                UploadedAt = DateTime.UtcNow
            });

            await db.SaveChangesAsync();
            TempData["Success"] = "Assessor document uploaded successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        var document = await db.AssessorDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (document is null) return NotFound();

        var path = storage.GetPath(document.StoredFileName);
        if (!System.IO.File.Exists(path)) return NotFound();

        return PhysicalFile(path, document.ContentType, document.OriginalFileName);
    }

    private async Task LoadCoursesAsync(int[]? selectedIds = null)
    {
        ViewBag.Courses = await db.Courses.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
        ViewBag.SelectedCourseIds = selectedIds ?? [];
    }
}
