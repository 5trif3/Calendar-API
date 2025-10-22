using System.ComponentModel.DataAnnotations;

namespace CalendarAPI.Models
{
    public class Event
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public required string StartDate { get; set; }
        [Required]
        public int VenueId { get; set; }
    }
}
