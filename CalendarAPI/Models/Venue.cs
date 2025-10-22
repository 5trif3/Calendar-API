using System.ComponentModel.DataAnnotations;

namespace CalendarAPI.Models
{
    public class Venue
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public required string Location { get; set; }
    }
}
