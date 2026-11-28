using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class SubjectController(AppDbContext _context) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(Subject subject)
    {

        if (ProfanityFilter.ContainsProfanity(subject.Title) || ProfanityFilter.ContainsProfanity(subject.BodyText))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";

            return RedirectToAction("Index", "Category", new { id = subject.CategoryId });
        }
        
        var tenMin = subject.Date.AddMinutes(-10);
        
        var isDupe = await _context.Subjects.AnyAsync(r => 
            r.Title.Equals(subject.Title) && r.BodyText.Equals(subject.BodyText) && r.Date > tenMin);

        if (isDupe)
        {
            TempData["Error"] = "Inget spam tack";
            return RedirectToAction("CategorySubjects", "Category", new { id = subject.CategoryId });
        }

        _context.Add(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("CategorySubjects", "Category", new {id = subject.CategoryId});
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
    public async Task<IActionResult> Update(Subject subject)
    {
        _context.Update(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = subject.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        var categoryId = subject.CategoryId;

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("CategorySubjects", "Category", new { id = categoryId });
    }

}