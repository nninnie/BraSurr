using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class CategoryController(AppDbContext _context) : Controller
{
    // Startsidan: alla kategorier grupperade i sektioner, med antal och senaste inlägg.
    public async Task<IActionResult> Index()
    {
        var rows = await _context.Categories
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Title)
            .Select(c => new CategoryRow
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Section = c.Section,
                SubjectCount = c.Subjects.Count,
                PostCount = c.Subjects.Count + c.Subjects.Sum(s => s.Replies.Count),
                Latest = c.Subjects
                    .OrderByDescending(s => s.LastActivity)
                    .Select(s => new LatestPost
                    {
                        SubjectId = s.Id,
                        SubjectTitle = s.Title,
                        Date = s.LastActivity,
                        // Den som skrev senast: det senaste svaret, eller trådstartaren om tråden saknar svar.
                        AuthorName = s.Replies
                            .OrderByDescending(r => r.Date)
                            .Select(r => r.Author!.UserName)
                            .FirstOrDefault() ?? s.Author!.UserName
                    })
                    .FirstOrDefault()
            })
            .ToListAsync();

        return View(rows);
    }

    // En kategori: trådlistan med sortering och sidor.
    public async Task<IActionResult> CategorySubjects(int id, Sorted sorted = Sorted.LatestActivity, int page = 1)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        // Fästa trådar ligger alltid överst, sedan sorteras resten.
        var pinnedFirst = _context.Subjects
            .Where(s => s.CategoryId == id)
            .OrderByDescending(s => s.IsPinned);

        var query = sorted switch
        {
            Sorted.Newest => pinnedFirst.ThenByDescending(s => s.Date),
            Sorted.MostReplies => pinnedFirst.ThenByDescending(s => s.Replies.Count),
            Sorted.Alphabetical => pinnedFirst.ThenBy(s => s.Title),
            _ => pinnedFirst.ThenByDescending(s => s.LastActivity)
        };

        var totalPages = Paging.TotalPages(await query.CountAsync(), Paging.SubjectsPerPage);
        page = Paging.Clamp(page, totalPages);

        var subjects = await query
            .Skip((page - 1) * Paging.SubjectsPerPage)
            .Take(Paging.SubjectsPerPage)
            .Select(s => new SubjectRow
            {
                Id = s.Id,
                Title = s.Title,
                AuthorName = s.Author!.UserName,
                ReplyCount = s.Replies.Count,
                IsPinned = s.IsPinned,
                IsLocked = s.IsLocked,
                LastActivity = s.LastActivity,
                LastPosterName = s.Replies
                    .OrderByDescending(r => r.Date)
                    .Select(r => r.Author!.UserName)
                    .FirstOrDefault() ?? s.Author!.UserName
            })
            .ToListAsync();

        var model = new CategoryPageViewModel
        {
            Category = category,
            Subjects = subjects,
            Sorted = sorted,
            Pager = new PagerModel
            {
                Page = page,
                TotalPages = totalPages,
                Controller = "Category",
                Action = "CategorySubjects",
                RouteValues = new() { ["id"] = id.ToString(), ["sorted"] = sorted.ToString() }
            }
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(string title, string section, string? description)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(section))
        {
            TempData["Error"] = "Kategorin behöver ett namn och en sektion.";
            return RedirectToAction("Index");
        }

        if (ProfanityFilter.ContainsProfanity(title))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";
            return RedirectToAction("Index");
        }

        var sortOrder = await _context.Categories.CountAsync() + 1;
        _context.Categories.Add(new Category
        {
            Title = title.Trim(),
            Section = section.Trim(),
            Description = description?.Trim() ?? "",
            SortOrder = sortOrder
        });
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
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

        // Trådarna och svaren i kategorin tas bort samtidigt (cascade delete i databasen).
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
