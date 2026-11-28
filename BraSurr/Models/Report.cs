using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

// En anmälan av ett inlägg. Moderatorerna ser alla anmälningar som inte är hanterade.
public class Report
{
    public int Id { get; set; }

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    // Null betyder att det är trådstarten (#1) som är anmäld.
    public int? ReplyId { get; set; }
    public Reply? Reply { get; set; }

    [Required, StringLength(200)]
    public string Reason { get; set; } = "";

    public string? ReporterId { get; set; }
    public AppUser? Reporter { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;
    public bool IsHandled { get; set; }
}
