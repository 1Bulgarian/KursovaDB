using Microsoft.EntityFrameworkCore;
using KursovaDB.Models;

namespace KursovaDB.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Voter> Voters { get; set; }
        public DbSet<VotingOption> VotingOptions { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Create unique index on HashedEGN to prevent duplicate voters
            modelBuilder.Entity<Voter>()
                .HasIndex(v => v.HashedEGN)
                .IsUnique();

            // Create unique index to prevent a voter from voting multiple times for the same option
            modelBuilder.Entity<Vote>()
                .HasIndex(v => new { v.VoterId, v.VotingOptionId })
                .IsUnique();
        }
    }
}

