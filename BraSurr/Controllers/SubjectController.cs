using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class SubjectController(AppDbContext _context) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(Subject subject)
    {
        if (string.IsNullOrWhiteSpace(subject.Title) || string.IsNullOrWhiteSpace(subject.BodyText))
        {
            TempData["Error"] = "Tråden behöver både rubrik och text.";
            return RedirectToAction("CategorySubjects", "Category", new { id = subject.CategoryId });
        }

        if (ProfanityFilter.ContainsProfanity(subject.Title) || ProfanityFilter.ContainsProfanity(subject.BodyText))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";
            return RedirectToAction("CategorySubjects", "Category", new { id = subject.CategoryId });
        }

        subject.Date = DateTime.Now;
        var tenMin = subject.Date.AddMinutes(-10);

        var isDupe = await _context.Subjects.AnyAsync(s =>
            s.Title == subject.Title && s.BodyText == subject.BodyText && s.Date > tenMin);

        if (isDupe)
        {
            TempData["Error"] = "Inget spam tack";
            return RedirectToAction("CategorySubjects", "Category", new { id = subject.CategoryId });
        }

        _context.Add(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = subject.Id });
    }

    public async Task<IActionResult> Index(int id)
    {
        var subject = await _context.Subjects
            .Include(s => s.Category)
            .Include(s => s.Replies)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subject == null)
        {
            return NotFound();
        }

        return View(subject);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
        {
            return NotFound();
        }

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("CategorySubjects", "Category", new { id = subject.CategoryId });
    }
}
