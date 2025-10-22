using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using CalendarAPI.Interface;
using CalendarAPI.Models;
using Newtonsoft.Json;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace CalendarAPI.Services
{
    public class S3Service(IConfiguration config, HttpClient httpClient) : IS3Service
    {
        private readonly IConfiguration _config = config;
        private readonly HttpClient _httpClient = httpClient;

        public async Task<S3BucketClass> GetEventsAndVenuesFromS3()
        {
            try
            {
                string source = _config["AWSS3:url"];
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(source);
                httpResponse.EnsureSuccessStatusCode();

                string deserializedResponse = await httpResponse.Content.ReadAsStringAsync();
                S3BucketClass response = JsonConvert.DeserializeObject<S3BucketClass>(deserializedResponse);

                if (response == null)
                {
                    return new S3BucketClass
                    {
                        Events = [],
                        Venues = [],
                    };
                }
                return response;
            }
            catch
            {
                return new S3BucketClass
                {
                    Events = [],
                    Venues = [],
                }; ;
            }
        }

        public async Task<List<EventListingDto>> GetEventsListByMonthYear(int month, int year)
        {
            try
            {
                var eventsAndVenues = await GetEventsAndVenuesFromS3();
                List<Venue> venuesList = eventsAndVenues.Venues ?? [];
                List<Event> eventsList = eventsAndVenues.Events.OrderByDescending(e => e.StartDate).ToList() ?? [];
                var result = from e in eventsList
                             join v in venuesList on e.VenueId equals v.Id
                             where ConvertDateStringToDateTime(e.StartDate).Month == month && ConvertDateStringToDateTime(e.StartDate).Year == year
                             select new EventListingDto
                             {
                                 EventId = e.Id,
                                 EventName = e.Name,
                                 EventDescription = e.Description,
                                 StartDate = e.StartDate,
                                 VenueId = e.VenueId,
                                 VenueName = v.Name,
                                 Capacity = v.Capacity,
                                 Location = v.Location
                             };

                return [.. result];
            }
            catch
            {
                return [];
            }
        }

        //NOTE: Can be moved to a util class
        private static DateTime ConvertDateStringToDateTime(string dateString)
        {
            //string format = "yyyy-MM-ddTHH:mm:ssZ";
            //DateTime datetime = DateTime.ParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
            DateTime dateTime = DateTime.Parse(dateString);
            return dateTime;
        }
    }
}