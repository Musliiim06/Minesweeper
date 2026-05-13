using Microsoft.EntityFrameworkCore;
using Minesweeper.Models;

namespace Minesweeper.Data
{
    public class ScoresContext : DbContext
    {
        public DbSet<ScoreRecord> Scores => Set<ScoreRecord>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={AppContext.BaseDirectory}scores.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ScoreRecord>();
        }
    }
}
