using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BraSurr.Models
{
    public class Reply
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string BodyText { get; set; }
        public DateTime Date { get; set; }

        public int SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public Subject Subject { get; set; }
    }
}
