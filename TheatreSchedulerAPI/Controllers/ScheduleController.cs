using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using TheatreSchedulerAPI.Data;
using TheatreSchedulerAPI.Models;

namespace TheatreSchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly TheatreContext _context;

        public ScheduleController(TheatreContext context)
        {
            _context = context;
        }

        public record AvailableSlot(DateTime Start, DateTime End);

        // GET api/schedule/availableslots?sceneIds=1&sceneIds=2
        [HttpGet("availableslots")]
        public IActionResult GetAvailableSlots([FromQuery] int[] sceneIds)
        {
            var slots = ComputeAvailableSlots(sceneIds);
            return Ok(slots);
        }

        private List<AvailableSlot> ComputeAvailableSlots(int[] sceneIds)
        {
            // get assignments and actors
            var assignments = _context.SceneAssignments
                .Where(sa => sceneIds.Contains(sa.SceneId))
                .ToList();
            var actorIds = assignments.Select(a => a.ActorId).Distinct().ToList();

            int minutesPerEinsatz = 10;
            int totalMinutes = assignments.Sum(a => a.Einsaetze) * minutesPerEinsatz;

            var results = new List<AvailableSlot>();
            var today = DateTime.Today;
            for (int i = 0; i < 30; i++)
            {
                var date = today.AddDays(i);
                // skip saturday
                if (date.DayOfWeek == DayOfWeek.Saturday) continue;
                var slotsForDay = date.DayOfWeek == DayOfWeek.Sunday
                    ? new List<(TimeSpan start, TimeSpan end)> { (new TimeSpan(18,0,0), new TimeSpan(21,0,0)) }
                    : new List<(TimeSpan start, TimeSpan end)> { (new TimeSpan(19,0,0), new TimeSpan(21,30,0)) };

                foreach (var (start, end) in slotsForDay)
                {
                    var slotStart = date.Date + start;
                    var slotEnd = date.Date + end;

                    // check venue unavailability
                    bool venueFree = !_context.VenueUnavailabilities.Any(v => v.Start < slotEnd && v.End > slotStart);
                    if (!venueFree) continue;

                    // check actors availability
                    bool actorsFree = true;
                    foreach (var actorId in actorIds)
                    {
                        var hasConflict = _context.Unavailabilities.Any(u =>
                            u.ActorId == actorId && u.Start < slotEnd && u.End > slotStart);
                        if (hasConflict) { actorsFree = false; break; }
                    }
                    if (!actorsFree) continue;

                    if ((slotEnd - slotStart).TotalMinutes >= totalMinutes)
                    {
                        results.Add(new AvailableSlot(slotStart, slotEnd));
                    }
                }
            }

            return results;
        }
    }
}
