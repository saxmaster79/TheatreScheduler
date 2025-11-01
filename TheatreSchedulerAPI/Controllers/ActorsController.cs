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
    public class ActorsController : ControllerBase
    {
        private readonly TheatreContext _context;

        public ActorsController(TheatreContext context)
        {
            _context = context;
        }

        // GET: api/actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Actor>>> GetActors()
        {
            return await _context.Actors.ToListAsync();
        }

        // POST: api/actors
        [HttpPost]
        public async Task<ActionResult<Actor>> PostActor([FromBody] Actor actor)
        {
            if (string.IsNullOrWhiteSpace(actor.Name))
            {
                return BadRequest("Name is required");
            }
            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetActors), new { id = actor.Id }, actor);
        }
    }
}