using Lavrova_LR2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lavrova_LR2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Theatre> Theatres { get; set; }
        public DbSet<Performance> Performances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Theatre>()
                .HasMany(t => t.Performances)
                .WithOne(p => p.Theatre)
                .HasForeignKey(p => p.TheatreId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
