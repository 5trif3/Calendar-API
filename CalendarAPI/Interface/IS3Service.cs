using CalendarAPI.Models;
using CalendarAPI.Services;

namespace CalendarAPI.Interface
{
    public interface IS3Service
    {
        Task<S3BucketClass> GetEventsAndVenuesFromS3();
        Task<List<EventListingDto>> GetEventsListByMonthYear(int month, int year);
    }
}
