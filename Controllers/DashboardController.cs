using Lesiba.TrainingSolution.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lesiba.TrainingSolution.Controllers;

[Authorize]
public class DashboardController(LesibaDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.LearnerCount = await db.Learners.CountAsync();
        ViewBag.AssessorCount = await db.Assessors.CountAsync();
        ViewBag.CourseCount = await db.Courses.CountAsync();
        ViewBag.PendingDocuments = await db.LearnerDocuments.CountAsync(x => !x.IsVerified);
        ViewBag.RecentLearners = await db.Learners.OrderByDescending(x => x.DateRegistered).Take(8).ToListAsync();
        return View();
    }
}