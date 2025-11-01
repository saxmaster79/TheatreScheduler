using Microsoft.EntityFrameworkCore;
using TheatreSchedulerAPI.Models;

namespace TheatreSchedulerAPI.Data
{
    public class TheatreContext : DbContext
    {
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Scene> Scenes { get; set; }
        public DbSet<SceneAssignment> SceneAssignments { get; set; }
        public DbSet<Unavailability> Unavailabilities { get; set; }
        public DbSet<VenueUnavailability> VenueUnavailabilities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=theatre.db");
    }
}
