using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class ReplyController(AppDbContext _context, UserManager<AppUser> userManager) : Controller
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(int subjectId, string bodyText)
    {
        var subject = await _context.Subjects.FindAsync(subjectId);
        if (subject == null)
        {
            return NotFound();
        }

        if (subject.IsLocked)
        {
            TempData["Error"] = "Tråden är låst.";
            return RedirectToAction("Index", "Subject", new { id = subjectId });
        }

        var error = await ValidateAsync(subjectId, bodyText);
        if (error != null)
        {
            TempData["Error"] = error;
            // Texten sparas, så att den finns kvar i svarsrutan.
            TempData["Draft"] = bodyText;
            return RedirectToAction("Index", "Subject", new { id = subjectId, page = int.MaxValue }, "svara");
        }

        var reply = new Reply
        {
            SubjectId = subjectId,
            BodyText = bodyText.Trim(),
            AuthorId = userManager.GetUserId(User),
            Date = DateTime.Now
        };
        _context.Replies.Add(reply);
        subject.LastActivity = reply.Date;
        await _context.SaveChangesAsync();

        // Skickar användaren till sidan och inlägget där svaret hamnade.
        var postNumber = await _context.Replies.CountAsync(r => r.SubjectId == subjectId) + 1;
        var page = Paging.TotalPages(postNumber, Paging.PostsPerPage);

        return RedirectToAction("Index", "Subject", new { id = subjectId, page }, $"post-{postNumber}");
    }

    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Delete(int id)
    {
        var reply = await _context.Replies.FindAsync(id);
        if (reply == null)
        {
            return NotFound();
        }

        _context.Replies.Remove(reply);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
    }

    // Returnerar ett felmeddelande, eller null om svaret är okej.
    private async Task<string?> ValidateAsync(int subjectId, string bodyText)
    {
        if (string.IsNullOrWhiteSpace(bodyText))
        {
            return "Svaret kan inte vara tomt.";
        }

        if (ProfanityFilter.ContainsProfanity(bodyText))
        {
            return "Dåligt ord, bli bättre som person.";
        }

        // Samma text från samma person i samma tråd inom tio minuter räknas som spam.
        var authorId = userManager.GetUserId(User);
        var tenMinutesAgo = DateTime.Now.AddMinutes(-10);
        var isDupe = await _context.Replies.AnyAsync(r =>
            r.AuthorId == authorId && r.SubjectId == subjectId && r.BodyText == bodyText.Trim() && r.Date > tenMinutesAgo);

        return isDupe ? "Inget spam tack" : null;
    }
}
