using Microsoft.EntityFrameworkCore;
using PlayerManagement.Models;

namespace PlayerManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> op) : base(op) { }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainerSkill> TrainerSkills { get; set; }
        public DbSet<Skill> Skills { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Skill>().HasData(
               new Skill { SkillId = 1, SkillName = "Batting" },
               new Skill { SkillId = 2, SkillName = "Bowling" },
               new Skill { SkillId = 3, SkillName = "Fielding" }
              );
            base.OnModelCreating(modelBuilder);
        }

    }
}
