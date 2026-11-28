using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

// Anmälningar av inlägg. Medlemmar anmäler, moderatorer och admins hanterar.
public class ModerationController(AppDbContext _context, UserManager<AppUser> userManager) : Controller
{
    // Listan med anmälningar som inte är hanterade än.
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Index()
    {
        var reports = await _context.Reports
            .Where(r => !r.IsHandled)
            .OrderBy(r => r.Date)
            .Select(r => new ReportRow
            {
                Id = r.Id,
                SubjectId = r.SubjectId,
                SubjectTitle = r.Subject.Title,
                // Samma uträkning som i sökningen: antal äldre svar + 2.
                PostNumber = r.Reply == null ? 1 : r.Subject.Replies.Count(other => other.Date < r.Reply.Date) + 2,
                PostAuthorName = r.Reply == null ? r.Subject.Author!.UserName : r.Reply.Author!.UserName,
                PostText = r.Reply == null ? r.Subject.BodyText : r.Reply.BodyText,
                Reason = r.Reason,
                ReporterName = r.Reporter!.UserName,
                Date = r.Date
            })
            .ToListAsync();

        return View(reports);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Report(int subjectId, int? replyId, int postNumber, string reason)
    {
        var subjectExists = await _context.Subjects.AnyAsync(s => s.Id == subjectId);
        var replyIsValid = replyId == null || await _context.Replies.AnyAsync(r => r.Id == replyId && r.SubjectId == subjectId);
        if (!subjectExists || !replyIsValid)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            TempData["Error"] = "Skriv varför du anmäler inlägget.";
        }
        else
        {
            _context.Reports.Add(new Report
            {
                SubjectId = subjectId,
                ReplyId = replyId,
                Reason = reason.Trim().Length > 200 ? reason.Trim()[..200] : reason.Trim(),
                ReporterId = userManager.GetUserId(User)
            });
            await _context.SaveChangesAsync();
            TempData["Message"] = "Tack! En moderator tittar på inlägget.";
        }

        var page = Paging.TotalPages(postNumber, Paging.PostsPerPage);
        return RedirectToAction("Index", "Subject", new { id = subjectId, page }, $"post-{postNumber}");
    }

    // Markerar en anmälan som hanterad, så att den försvinner från listan.
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Handle(int id)
    {
        var report = await _context.Reports.FindAsync(id);
        if (report == null)
        {
            return NotFound();
        }

        report.IsHandled = true;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
