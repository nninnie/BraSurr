using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Title { get; set; } = "";

    [StringLength(120)]
    public string Description { get; set; } = "";

    // Rubriken som kategorin visas under på startsidan, till exempel "Hem och fritid".
    [Required, StringLength(40)]
    public string Section { get; set; } = "Övrigt";

    // Bestämmer ordningen på startsidan.
    public int SortOrder { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
