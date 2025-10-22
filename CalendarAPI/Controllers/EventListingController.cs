using CalendarAPI.Interface;
using CalendarAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalendarAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventListingController(IS3Service s3Service) : Controller
    {
        private readonly IS3Service _s3Service = s3Service;

        [HttpGet("/events/{month}/{year}")]
        public async Task<ActionResult<S3BucketClass>> GetEventListings(int month, int year)
        {
            try
            {
                var eventList = await _s3Service.GetEventsListByMonthYear(month, year);
                return Ok(eventList);
            }
            catch
            {
                return BadRequest("Error");
            }
        }
    }
}
