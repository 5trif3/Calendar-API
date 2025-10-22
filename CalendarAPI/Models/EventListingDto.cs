namespace CalendarAPI.Models
{
    public class EventListingDto
    {
        public int EventId { get; set; }
        public required string EventName { get; set; }
        public string? EventDescription { get; set; }
        public required string StartDate { get; set; }
        public int VenueId { get; set; }
        public required string VenueName { get; set; }
        public int Capacity { get; set; }
        public required string Location { get; set; }
    }
}
