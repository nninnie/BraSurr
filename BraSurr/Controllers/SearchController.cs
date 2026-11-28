using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

// Söker i trådrubriker, trådstarter och svar.
public class SearchController(AppDbContext _context) : Controller
{
    private const int HitsPerPage = 20;
    private const int MaxHits = 200;

    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        var model = new SearchViewModel { Query = q?.Trim() ?? "" };

        if (model.Query.Length < 2)
        {
            return View(model);
        }

        // LIKE i SQLite skiljer inte på stora och små bokstäver (gäller a–z, inte å, ä och ö).
        var pattern = SearchText.ToLikePattern(model.Query);

        var subjectHits = await _context.Subjects
            .Where(s => EF.Functions.Like(s.Title, pattern, "\\") || EF.Functions.Like(s.BodyText, pattern, "\\"))
            .OrderByDescending(s => s.Date)
            .Take(MaxHits)
            .Select(s => new SearchHit
            {
                SubjectId = s.Id,
                SubjectTitle = s.Title,
                CategoryTitle = s.Category.Title,
                AuthorName = s.Author!.UserName,
                Date = s.Date,
                PostNumber = 1,
                Snippet = s.BodyText
            })
            .ToListAsync();

        var replyHits = await _context.Replies
            .Where(r => EF.Functions.Like(r.BodyText, pattern, "\\"))
            .OrderByDescending(r => r.Date)
            .Take(MaxHits)
            .Select(r => new SearchHit
            {
                SubjectId = r.SubjectId,
                SubjectTitle = r.Subject.Title,
                CategoryTitle = r.Subject.Category.Title,
                AuthorName = r.Author!.UserName,
                Date = r.Date,
                // Svarets nummer i tråden: antal äldre svar + 2 (trådstarten är #1).
                PostNumber = r.Subject.Replies.Count(other => other.Date < r.Date) + 2,
                Snippet = r.BodyText
            })
            .ToListAsync();

        var allHits = subjectHits.Concat(replyHits)
            .OrderByDescending(h => h.Date)
            .Take(MaxHits)
            .ToList();

        var totalPages = Paging.TotalPages(allHits.Count, HitsPerPage);
        page = Paging.Clamp(page, totalPages);

        model.TotalHits = allHits.Count;
        model.Hits = allHits.Skip((page - 1) * HitsPerPage).Take(HitsPerPage).ToList();
        foreach (var hit in model.Hits)
        {
            hit.Snippet = SearchText.Snippet(hit.Snippet, model.Query);
        }

        model.Pager = new PagerModel
        {
            Page = page,
            TotalPages = totalPages,
            Controller = "Search",
            Action = "Index",
            RouteValues = new() { ["q"] = model.Query }
        };

        return View(model);
    }
}
