using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager,Learner Administrator,Compliance Officer")]
public class LearnersController(LesibaDbContext db, IFileStorageService storage) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Learner> query = db.Learners
            .AsNoTracking()
            .Include(x => x.EnrolledCourses);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.FirstNames.Contains(search) ||
                x.Surname.Contains(search) ||
                x.IdentificationNumber.Contains(search));
        }

        ViewBag.Search = search;
        var learners = await query
            .OrderBy(x => x.Surname)
            .ThenBy(x => x.FirstNames)
            .ToListAsync();

        return View(learners);
    }

    public IActionResult Create() => View(new Learner());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Learner model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (!string.IsNullOrWhiteSpace(model.IdentificationNumber) &&
            await db.Learners.AnyAsync(x => x.IdentificationNumber == model.IdentificationNumber))
        {
            ModelState.AddModelError(nameof(model.IdentificationNumber),
                "A learner with this identity number already exists.");
            return View(model);
        }

        model.CreatedByUserId = User.Identity?.Name;
        model.DateCreated = DateTime.UtcNow;

        db.Learners.Add(model);
        await db.SaveChangesAsync();

        db.AuditEntries.Add(new AuditEntry
        {
            UserId = User.Identity?.Name ?? "unknown",
            Action = "Created",
            EntityName = "Learner",
            EntityId = model.Id.ToString()
        });

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var learner = await db.Learners
            .Include(x => x.Documents)
            .Include(x => x.EnrolledCourses)
            .FirstOrDefaultAsync(x => x.Id == id);

        return learner is null ? NotFound() : View(learner);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(int id, IFormFile file, string documentType)
    {
        var learner = await db.Learners.FindAsync(id);
        if (learner is null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(documentType))
        {
            TempData["Error"] = "Select a document type.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var saved = await storage.SaveAsync(file);
            db.LearnerDocuments.Add(new LearnerDocument
            {
                LearnerId = id,
                DocumentType = documentType.Trim(),
                OriginalFileName = saved.OriginalFileName,
                StoredFileName = saved.StoredFileName,
                ContentType = saved.ContentType,
                FileSize = saved.Length,
                UploadedByUserId = User.Identity?.Name
            });
            await db.SaveChangesAsync();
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
        var doc = await db.LearnerDocuments.FindAsync(id);
        if (doc is null)
            return NotFound();

        var path = storage.GetPath(doc.StoredFileName);
        if (!System.IO.File.Exists(path))
            return NotFound();

        return PhysicalFile(path, doc.ContentType, doc.OriginalFileName);
    }

    [HttpPost, Authorize(Roles = "System Administrator,Training Manager,Compliance Officer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyDocument(int id, bool verified, string? notes)
    {
        var doc = await db.LearnerDocuments.FindAsync(id);
        if (doc is null)
            return NotFound();

        doc.IsVerified = verified;
        doc.VerificationNotes = notes;
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = doc.LearnerId });
    }
}
