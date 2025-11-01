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
    public class SceneAssignmentsController : ControllerBase
    {
        private readonly TheatreContext _context;
        public SceneAssignmentsController(TheatreContext context)
        {
            _context = context;
        }

        // GET: api/sceneassignments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SceneAssignment>>> GetAssignments()
        {
            return await _context.SceneAssignments
                .Include(sa => sa.Actor)
                .Include(sa => sa.Scene)
                .ToListAsync();
        }

        // POST: api/sceneassignments
        [HttpPost]
        public async Task<ActionResult<SceneAssignment>> PostAssignment([FromBody] SceneAssignment assignment)
        {
            // Validate existence of actor and scene
            var actorExists = await _context.Actors.AnyAsync(a => a.Id == assignment.ActorId);
            var sceneExists = await _context.Scenes.AnyAsync(s => s.Id == assignment.SceneId);
            if (!actorExists || !sceneExists)
            {
                return BadRequest("Actor or Scene not found");
            }
            _context.SceneAssignments.Add(assignment);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAssignments), new { id = assignment.Id }, assignment);
        }
    }
}