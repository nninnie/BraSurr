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
    public async Task<IActionResult> Create(Reply reply)
    {
        if (string.IsNullOrWhiteSpace(reply.BodyText))
        {
            TempData["Error"] = "Svaret kan inte vara tomt.";
            return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
        }

        if (ProfanityFilter.ContainsProfanity(reply.BodyText))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";
            return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
        }

        reply.Date = DateTime.Now;
        reply.AuthorId = userManager.GetUserId(User);
        var tenMin = reply.Date.AddMinutes(-10);

        // Samma text i samma tråd inom tio minuter räknas som spam.
        var isDupe = await _context.Replies.AnyAsync(r =>
            r.AuthorId == reply.AuthorId && r.SubjectId == reply.SubjectId && r.BodyText == reply.BodyText && r.Date > tenMin);

        if (isDupe)
        {
            TempData["Error"] = "Inget spam tack";
            return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
        }

        _context.Add(reply);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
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
}
