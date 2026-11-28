using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

// En tråd. Texten i BodyText är trådens första inlägg (#1).
public class Subject
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Required]
    public string BodyText { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Now;

    // Uppdateras vid varje nytt svar, så att trådlistan kan sorteras på senaste aktivitet.
    public DateTime LastActivity { get; set; } = DateTime.Now;

    // Moderering: en fäst tråd ligger alltid överst, och en låst tråd går inte att svara i.
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public string? AuthorId { get; set; }
    public AppUser? Author { get; set; }

    public ICollection<Reply> Replies { get; set; } = new List<Reply>();
}
