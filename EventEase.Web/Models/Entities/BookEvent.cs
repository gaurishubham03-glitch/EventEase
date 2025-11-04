using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Web.Models.Entities
{
    public class BookEvent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }   // Auto-increment primary key
        public string VisitorName { get; set; } = string.Empty;
        public string VisitorContact { get; set; } = string.Empty;
        public string VisitorEmail { get; set; } = string.Empty;
    }
}
