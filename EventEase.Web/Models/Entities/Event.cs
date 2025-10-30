namespace EventEase.Web.Models.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public string Nmae { get; set; }  = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
