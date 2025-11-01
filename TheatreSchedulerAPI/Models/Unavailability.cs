using System;

namespace TheatreSchedulerAPI.Models
{
    public class Unavailability
    {
        public int Id { get; set; }
        public int ActorId { get; set; }
        public Actor Actor { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
