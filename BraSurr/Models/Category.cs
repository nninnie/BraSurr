using System.ComponentModel.DataAnnotations;

namespace BraSurr.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
