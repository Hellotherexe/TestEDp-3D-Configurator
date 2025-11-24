using Microsoft.EntityFrameworkCore;
using TestEDp.Models;

namespace TestEDp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ShirtDesign> ShirtDesigns { get; set; }

        // ADD THIS LINE if it is missing:
        public DbSet<DesignLayer> DesignLayers { get; set; }
    }
}