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
    public class UnavailabilitiesController : ControllerBase
    {
        private readonly TheatreContext _context;
        public UnavailabilitiesController(TheatreContext context)
        {
            _context = context;
        }

        // GET: api/unavailabilities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Unavailability>>> GetUnavailabilities()
        {
            return await _context.Unavailabilities.Include(u => u.Actor).ToListAsync();
        }

        // POST: api/unavailabilities
        [HttpPost]
        public async Task<ActionResult<Unavailability>> PostUnavailability([FromBody] Unavailability unavailability)
        {
            var actorExists = await _context.Actors.AnyAsync(a => a.Id == unavailability.ActorId);
            if (!actorExists)
            {
                return BadRequest("Actor not found");
            }
            _context.Unavailabilities.Add(unavailability);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUnavailabilities), new { id = unavailability.Id }, unavailability);
        }
    }
}