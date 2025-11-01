using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheatreSchedulerAPI.Data;
using TheatreSchedulerAPI.Models;

namespace TheatreSchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VenueUnavailabilitiesController : ControllerBase
    {
        private readonly TheatreContext _context;
        public VenueUnavailabilitiesController(TheatreContext context)
        {
            _context = context;
        }

        // GET: api/venueunavailabilities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VenueUnavailability>>> GetVenueUnavailabilities()
        {
            return await _context.VenueUnavailabilities.ToListAsync();
        }

        // POST: api/venueunavailabilities
        [HttpPost]
        public async Task<ActionResult<VenueUnavailability>> PostVenueUnavailability([FromBody] VenueUnavailability unavailability)
        {
            _context.VenueUnavailabilities.Add(unavailability);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVenueUnavailabilities), new { id = unavailability.Id }, unavailability);
        }
    }
}