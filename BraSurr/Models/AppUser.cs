using Microsoft.AspNetCore.Identity;

namespace BraSurr.Models;

// En medlem i forumet. IdentityUser innehåller redan användarnamn och lösenordshash.
public class AppUser : IdentityUser
{
    public DateTime Joined { get; set; } = DateTime.Now;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    public ICollection<Reply> Replies { get; set; } = new List<Reply>();
}
