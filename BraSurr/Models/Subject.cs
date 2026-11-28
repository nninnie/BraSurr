using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BraSurr.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string BodyText { get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        
        
        public ICollection<Reply> Replies { get; set; } = new List<Reply>();
    }
}
