using System.Collections.Generic;

namespace TheatreSchedulerAPI.Models
{
    public class Scene
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<SceneAssignment> Assignments { get; set; } = new();
    }
}
