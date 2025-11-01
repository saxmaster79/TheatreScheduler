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
    public class ScenesController : ControllerBase
    {
        private readonly TheatreContext _context;
        public ScenesController(TheatreContext context)
        {
            _context = context;
        }

        // GET: api/scenes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Scene>>> GetScenes()
        {
            return await _context.Scenes.Include(s => s.Assignments).ToListAsync();
        }

        // POST: api/scenes
        [HttpPost]
        public async Task<ActionResult<Scene>> PostScene([FromBody] Scene scene)
        {
            if (string.IsNullOrWhiteSpace(scene.Title))
            {
                return BadRequest("Title is required");
            }
            _context.Scenes.Add(scene);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetScenes), new { id = scene.Id }, scene);
        }
    }
}