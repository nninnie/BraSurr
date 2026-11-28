using BraSurr.Data;
using Microsoft.AspNetCore.Mvc;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class ReplyController(AppDbContext _context) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(Reply reply)
    {
        
        if (ProfanityFilter.ContainsProfanity(reply.BodyText))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";

            return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
        }
        
        reply.Date = DateTime.Now;

        var tenMin = reply.Date.AddMinutes(-10);
        
        var isDupe = await _context.Replies.AnyAsync(r => 
            r.BodyText.Equals(reply.BodyText) && r.Date > tenMin);

        if (isDupe)
        {
            TempData["Error"] = "Inget spam tack";
            return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
        }
        
        _context.Add(reply);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
    }

    public async Task<IActionResult> Index(int id)
    {
        var reply = await _context.FindAsync<Reply>(id);

        if (reply == null)
        {
            return NotFound();
        }

        return View(reply);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(Reply reply)
    {
        _context.Update(reply);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Subject", new { id = reply.SubjectId });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var reply = await _context.Replies.FindAsync(id);
        var subjectId = reply.SubjectId;

        _context.Replies.Remove(reply);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Subject", new {id = subjectId});
    }

}