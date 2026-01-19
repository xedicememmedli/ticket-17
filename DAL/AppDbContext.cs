using Microsoft.EntityFrameworkCore;
using Simulationticket17.Models;

namespace Simulationticket17.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Worker>Workers { get; set; }
        public DbSet<Designation> Designations { get; set; }
    }
}
