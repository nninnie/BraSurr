using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

// Ett svar i en tråd.
public class Reply
{
    public int Id { get; set; }

    [Required]
    public string BodyText { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Now;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public string? AuthorId { get; set; }
    public AppUser? Author { get; set; }
}
