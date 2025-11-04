using Ihub.Models;
using Microsoft.EntityFrameworkCore;

namespace Ihub
{
    public class IhubDbContext : DbContext
    {
        public IhubDbContext(DbContextOptions<IhubDbContext> options) : base(options) { }

        public DbSet<Plat> Plats { get; set; }
        public DbSet<ValeursNutritives> ValeursNutritives { get; set; }
        public DbSet<Calendrier> Calendrier { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
