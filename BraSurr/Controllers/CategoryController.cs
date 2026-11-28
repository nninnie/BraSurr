using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class CategoryController(AppDbContext _context) : Controller
{
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(Category category)
    {
        if (ProfanityFilter.ContainsProfanity(category.Title))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";
            
            return RedirectToAction("Index");
        }
        
        _context.Add(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Index(Sorted sorted, string searchInput)
    {
        var categories = await _context.Categories
            .Include(c => c.Subjects).ThenInclude(s => s.Replies).ToListAsync();

        if (!string.IsNullOrEmpty(searchInput))
        {
            categories = categories.Where(c => c.Title.Contains(searchInput, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        categories = sorted switch
        {
            Sorted.AlphabeticalASC => categories.OrderBy(c => c.Title).ToList(),
            Sorted.AlphabeticalDES => categories.OrderByDescending(c => c.Title).ToList(),
            Sorted.CreatedDateASC => categories.OrderBy(c => c.Date).ToList(),
            Sorted.CreatedDateDES => categories.OrderByDescending(c => c.Date).ToList(),
            Sorted.NumberOfRepliesASC => categories.OrderBy(c => c.Subjects.Sum(s => s.Replies.Count())).ToList(),
            Sorted.NumberOfRepliesDES => categories.OrderByDescending(c => c.Subjects.Sum(s => s.Replies.Count())).ToList(),
            Sorted.ActivityASC => categories.OrderBy(c => c.Subjects.SelectMany(s => s.Replies).OrderBy(r => r.Date).Select(r => r.Date).FirstOrDefault()).ToList(),
            Sorted.ActivityDES => categories.OrderByDescending(c => c.Subjects.SelectMany(s => s.Replies).OrderByDescending(r => r.Date).Select(r => r.Date).FirstOrDefault()).ToList(),
            _ => categories
        };

        ViewData["SelectedSort"] = sorted.ToString();
        ViewData["SearchInput"] = searchInput;
        return View(categories);
    }
    
    public async Task<IActionResult> CategorySubjects(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Subjects)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(Category category)
    {
        _context.Update(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = category.Id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return NotFound();
        }
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

}