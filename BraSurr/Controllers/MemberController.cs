using BraSurr.Data;
using BraSurr.Models;
using BraSurr.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BraSurr.Controllers;

// Profilsidan för en medlem, till exempel /Member/Index/lisa_k.
public class MemberController(AppDbContext _context, UserManager<AppUser> userManager) : Controller
{
    public async Task<IActionResult> Index(string id)
    {
        var user = await userManager.FindByNameAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var staffRoles = await userManager.GetStaffRolesAsync();

        var model = new MemberViewModel
        {
            User = user,
            Role = staffRoles.GetValueOrDefault(user.Id),
            PostCount = await _context.Subjects.CountAsync(s => s.AuthorId == user.Id)
                        + await _context.Replies.CountAsync(r => r.AuthorId == user.Id),
            LatestSubjects = await _context.Subjects
                .Where(s => s.AuthorId == user.Id)
                .OrderByDescending(s => s.Date)
                .Take(10)
                .Select(s => new SubjectRow
                {
                    Id = s.Id,
                    Title = s.Title,
                    ReplyCount = s.Replies.Count,
                    LastActivity = s.LastActivity
                })
                .ToListAsync()
        };

        return View(model);
    }

    // Admin kan göra en medlem till moderator, eller ta bort rollen.
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> ToggleModerator(string id)
    {
        var user = await userManager.FindByNameAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (await userManager.IsInRoleAsync(user, Roles.Moderator))
        {
            await userManager.RemoveFromRoleAsync(user, Roles.Moderator);
        }
        else
        {
            await userManager.AddToRoleAsync(user, Roles.Moderator);
        }

        return RedirectToAction("Index", new { id });
    }
}
