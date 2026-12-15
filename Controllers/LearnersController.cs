using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize(Roles = "System Administrator,Training Manager,Learner Administrator,Compliance Officer")]
public class LearnersController(LesibaDbContext db, IFileStorageService storage) : Controller
{
    private async Task LoadFormDataAsync(int? selectedCourseId = null)
    {
        var courses = await db.Courses.AsNoTracking()
            .Include(x => x.Category)
            .Where(x => x.Status == "Active" || x.Status == "Draft")
            .OrderBy(x => x.Title)
            .ToListAsync();

        ViewBag.Courses = courses;
        ViewBag.SelectedCourseId = selectedCourseId;
    }

    public async Task<IActionResult> Index(string? search)
    {
        IQueryable<Learner> query = db.Learners.AsNoTracking()
            .Include(x => x.SelectedCourse)
            .Include(x => x.EnrolledCourses);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.FirstNames.Contains(search) || x.Surname.Contains(search) || x.IdentificationNumber.Contains(search));

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.Surname).ThenBy(x => x.FirstNames).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadFormDataAsync();
        return View(new Learner());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Learner model)
    {
        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model.CourseId);
            return View(model);
        }

        if (await db.Learners.AnyAsync(x => x.IdentificationNumber == model.IdentificationNumber))
        {
            ModelState.AddModelError(nameof(model.IdentificationNumber), "A learner with this South African ID number already exists.");
            await LoadFormDataAsync(model.CourseId);
            return View(model);
        }

        if (model.CourseId.HasValue)
        {
            var course = await db.Courses.FirstOrDefaultAsync(x => x.Id == model.CourseId.Value && x.Status != "Inactive");
            if (course is null)
            {
                ModelState.AddModelError(nameof(model.CourseId), "Select a valid active training programme.");
                await LoadFormDataAsync(model.CourseId);
                return View(model);
            }
            model.SelectedShortCourse = course.Title;
        }

        model.CreatedByUserId = User.Identity?.Name;
        model.DateCreated = DateTime.UtcNow;
        db.Learners.Add(model);
        await db.SaveChangesAsync();

        db.AuditEntries.Add(new AuditEntry { UserId = User.Identity?.Name ?? "unknown", Action = "Created", EntityName = "Learner", EntityId = model.Id.ToString() });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var learner = await db.Learners.Include(x => x.EnrolledCourses).FirstOrDefaultAsync(x => x.Id == id);
        if (learner is null) return NotFound();

        await LoadFormDataAsync(learner.CourseId);
        return View(learner);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Learner model)
    {
        if (id != model.Id) return BadRequest();
        var learner = await db.Learners.Include(x => x.EnrolledCourses).FirstOrDefaultAsync(x => x.Id == id);
        if (learner is null) return NotFound();

        if (await db.Learners.AnyAsync(x => x.Id != id && x.IdentificationNumber == model.IdentificationNumber))
            ModelState.AddModelError(nameof(model.IdentificationNumber), "Another learner already uses this South African ID number.");

        Course? selectedCourse = null;
        if (model.CourseId.HasValue)
        {
            selectedCourse = await db.Courses.FirstOrDefaultAsync(x => x.Id == model.CourseId.Value && x.Status != "Inactive");
            if (selectedCourse is null)
                ModelState.AddModelError(nameof(model.CourseId), "Select a valid active training programme.");
        }

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model.CourseId);
            return View(model);
        }

        learner.FirstNames = model.FirstNames;
        learner.Surname = model.Surname;
        learner.IdentificationNumber = model.IdentificationNumber;
        learner.DateOfBirth = model.DateOfBirth;
        learner.Gender = model.Gender;
        learner.Equity = model.Equity;
        learner.Citizenship = model.Citizenship;
        learner.DisabilityStatus = model.DisabilityStatus;
        learner.CurrentEmployment = model.CurrentEmployment;
        learner.Email = model.Email;
        learner.MobileNumber = model.MobileNumber;
        learner.HomeAddress = model.HomeAddress;
        learner.Province = model.Province;
        learner.PostalCode = model.PostalCode;
        learner.HighestQualification = model.HighestQualification;
        learner.HasConsentedToPopiaDataSharing = model.HasConsentedToPopiaDataSharing;
        learner.CourseId = model.CourseId;
        learner.SelectedCourse = selectedCourse;
        if (selectedCourse is not null)
            learner.SelectedShortCourse = selectedCourse.Title;
        learner.GrantReferenceNumber = model.GrantReferenceNumber;
        learner.FunderOrganisation = model.FunderOrganisation;
        learner.FunderPhysicalAddress = model.FunderPhysicalAddress;
        learner.FunderContactPerson = model.FunderContactPerson;
        learner.FunderContactNumber = model.FunderContactNumber;
        learner.ProgrammeDuration = model.ProgrammeDuration;
        learner.PossibleStartDate = model.PossibleStartDate;
        learner.Status = model.Status;

        await db.SaveChangesAsync();
        db.AuditEntries.Add(new AuditEntry { UserId = User.Identity?.Name ?? "unknown", Action = "Updated", EntityName = "Learner", EntityId = learner.Id.ToString() });
        await db.SaveChangesAsync();

        TempData["Success"] = "Learner details updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var learner = await db.Learners.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return learner is null ? NotFound() : View(learner);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var learner = await db.Learners.Include(x => x.Documents).FirstOrDefaultAsync(x => x.Id == id);
        if (learner is null) return NotFound();

        var documentPaths = learner.Documents.Select(x => storage.GetPath(x.StoredFileName)).ToList();
        db.Learners.Remove(learner);
        db.AuditEntries.Add(new AuditEntry { UserId = User.Identity?.Name ?? "unknown", Action = "Deleted", EntityName = "Learner", EntityId = id.ToString() });
        await db.SaveChangesAsync();

        foreach (var path in documentPaths)
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

        TempData["Success"] = "Learner record deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var learner = await db.Learners.Include(x => x.Documents).Include(x => x.EnrolledCourses).Include(x => x.SelectedCourse).FirstOrDefaultAsync(x => x.Id == id);
        return learner is null ? NotFound() : View(learner);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(int id, IFormFile file, string documentType)
    {
        var learner = await db.Learners.FindAsync(id);
        if (learner is null) return NotFound();
        if (string.IsNullOrWhiteSpace(documentType))
        {
            TempData["Error"] = "Select a document type.";
            return RedirectToAction(nameof(Details), new { id });
        }

        try
        {
            var saved = await storage.SaveAsync(file);
            db.LearnerDocuments.Add(new LearnerDocument { LearnerId = id, DocumentType = documentType.Trim(), OriginalFileName = saved.OriginalFileName, StoredFileName = saved.StoredFileName, ContentType = saved.ContentType, FileSize = saved.Length, UploadedByUserId = User.Identity?.Name });
            await db.SaveChangesAsync();
        }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        var doc = await db.LearnerDocuments.FindAsync(id);
        if (doc is null) return NotFound();
        var path = storage.GetPath(doc.StoredFileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, doc.ContentType, doc.OriginalFileName);
    }

    [HttpPost, Authorize(Roles = "System Administrator,Training Manager,Compliance Officer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyDocument(int id, bool verified, string? notes)
    {
        var doc = await db.LearnerDocuments.FindAsync(id);
        if (doc is null) return NotFound();
        doc.IsVerified = verified;
        doc.VerificationNotes = notes;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = doc.LearnerId });
    }
}