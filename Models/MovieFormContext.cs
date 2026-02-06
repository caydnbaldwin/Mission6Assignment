using Microsoft.EntityFrameworkCore;

namespace Mission6Assignment.Models
{
    public class MovieFormContext : DbContext
    {
        public MovieFormContext(DbContextOptions<MovieFormContext> options) : base (options) { }

        public DbSet<Form> Forms { get; set; }
    }
}
