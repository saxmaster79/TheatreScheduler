using System.Collections.Generic;

namespace TheatreSchedulerAPI.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Unavailability> Unavailability { get; set; } = new();
        public List<SceneAssignment> SceneAssignments { get; set; } = new();
    }
}
