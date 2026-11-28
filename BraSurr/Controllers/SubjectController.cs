using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

public class SubjectController(AppDbContext _context, UserManager<AppUser> userManager) : Controller
{
    // Visar en tråd. "quote" är numret på inlägget som ska citeras i svarsrutan.
    public async Task<IActionResult> Index(int id, int page = 1, int? quote = null)
    {
        var subject = await _context.Subjects
            .Include(s => s.Category)
            .Include(s => s.Author)
            .Include(s => s.Replies).ThenInclude(r => r.Author)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subject == null)
        {
            return NotFound();
        }

        // Alla inlägg i ordning: trådstarten är #1 och svaren får #2, #3 och så vidare.
        var posts = new List<PostView>
        {
            new()
            {
                Number = 1,
                AuthorId = subject.AuthorId,
                AuthorName = subject.Author?.UserName,
                AuthorJoined = subject.Author?.Joined,
                Date = subject.Date,
                BodyText = subject.BodyText
            }
        };

        var number = 2;
        foreach (var reply in subject.Replies.OrderBy(r => r.Date))
        {
            posts.Add(new PostView
            {
                Number = number++,
                ReplyId = reply.Id,
                AuthorId = reply.AuthorId,
                AuthorName = reply.Author?.UserName,
                AuthorJoined = reply.Author?.Joined,
                Date = reply.Date,
                BodyText = reply.BodyText
            });
        }

        var totalPages = Paging.TotalPages(posts.Count, Paging.PostsPerPage);
        page = Paging.Clamp(page, totalPages);
        var postsOnPage = posts
            .Skip((page - 1) * Paging.PostsPerPage)
            .Take(Paging.PostsPerPage)
            .ToList();

        await AddAuthorInfoAsync(postsOnPage);

        var model = new ThreadPageViewModel
        {
            Subject = subject,
            Posts = postsOnPage,
            TotalPosts = posts.Count,
            Pager = new PagerModel
            {
                Page = page,
                TotalPages = totalPages,
                Controller = "Subject",
                Action = "Index",
                RouteValues = new() { ["id"] = id.ToString() }
            }
        };

        var quotedPost = posts.FirstOrDefault(p => p.Number == quote);
        if (quotedPost != null)
        {
            model.QuoteText = PostFormatter.Quote(quotedPost.AuthorName ?? "borttagen", quotedPost.BodyText);
        }

        return View(model);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(int categoryId, string title, string bodyText)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == categoryId))
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(bodyText))
        {
            TempData["Error"] = "Tråden behöver både rubrik och text.";
            return RedirectToAction("CategorySubjects", "Category", new { id = categoryId });
        }

        if (title.Length > 120)
        {
            TempData["Error"] = "Rubriken får vara högst 120 tecken.";
            return RedirectToAction("CategorySubjects", "Category", new { id = categoryId });
        }

        if (ProfanityFilter.ContainsProfanity(title) || ProfanityFilter.ContainsProfanity(bodyText))
        {
            TempData["Error"] = "Dåligt ord, bli bättre som person.";
            return RedirectToAction("CategorySubjects", "Category", new { id = categoryId });
        }

        var authorId = userManager.GetUserId(User);
        var tenMinutesAgo = DateTime.Now.AddMinutes(-10);

        var isDupe = await _context.Subjects.AnyAsync(s =>
            s.AuthorId == authorId && s.Title == title && s.BodyText == bodyText && s.Date > tenMinutesAgo);

        if (isDupe)
        {
            TempData["Error"] = "Inget spam tack";
            return RedirectToAction("CategorySubjects", "Category", new { id = categoryId });
        }

        var subject = new Subject
        {
            CategoryId = categoryId,
            Title = title.Trim(),
            BodyText = bodyText.Trim(),
            AuthorId = authorId,
            Date = DateTime.Now,
            LastActivity = DateTime.Now
        };

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = subject.Id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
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

    // Fäst tråden överst i kategorin, eller ta bort fästningen.
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> TogglePin(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
        {
            return NotFound();
        }

        subject.IsPinned = !subject.IsPinned;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id });
    }

    // Lås tråden så att ingen kan svara, eller lås upp den igen.
    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> ToggleLock(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
        {
            return NotFound();
        }

        subject.IsLocked = !subject.IsLocked;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id });
    }

    // Lägger till antal inlägg och roll för författarna på sidan.
    private async Task AddAuthorInfoAsync(List<PostView> posts)
    {
        var authorIds = posts
            .Where(p => p.AuthorId != null)
            .Select(p => p.AuthorId!)
            .Distinct()
            .ToList();

        var postCounts = await _context.Users
            .Where(u => authorIds.Contains(u.Id))
            .Select(u => new { u.Id, Count = u.Subjects.Count + u.Replies.Count })
            .ToDictionaryAsync(u => u.Id, u => u.Count);

        var staffRoles = await userManager.GetStaffRolesAsync();

        foreach (var post in posts.Where(p => p.AuthorId != null))
        {
            post.AuthorPostCount = postCounts.GetValueOrDefault(post.AuthorId!);
            post.AuthorRole = staffRoles.GetValueOrDefault(post.AuthorId!);
        }
    }
}
