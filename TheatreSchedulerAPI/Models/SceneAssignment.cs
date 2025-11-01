namespace TheatreSchedulerAPI.Models
{
    public class SceneAssignment
    {
        public int Id { get; set; }
        public int SceneId { get; set; }
        public Scene Scene { get; set; }
        public int ActorId { get; set; }
        public Actor Actor { get; set; }
        public int Einsaetze { get; set; }
    }
}
