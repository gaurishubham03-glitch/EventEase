using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Web.Models
{
    public class AddEventOutModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }  // New unique ID
        //public int EventId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EventCategory { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string EventDescription { get; set; } = string.Empty;
        public string EventVenue { get; set; } = string.Empty;
        public string Eventime { get; set; } = string.Empty;
        public string OrganizerName { get; set; } = string.Empty;
        public string OrganizerAddress { get; set; } = string.Empty;
        public string OrganizerContact { get; set; } = string.Empty;
        public DateTime InsertDate { get; set; } = DateTime.Now;
    }
}
