using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Title { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Now;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
