using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Models.Entities;

namespace MentalHealthSupportSystem.Data
{
    public class MentalHealthDbContext : DbContext
    {
        // FIX: Remove generic type from constructor parameter
        public MentalHealthDbContext(DbContextOptions options) : base(options)
        {
        }
        
        // DbSets - these map to MySQL tables
        public DbSet<User> Users { get; set; }
        public DbSet<MentalHealthAssessment> MentalHealthAssessments { get; set; }
        public DbSet<CopingStrategy> CopingStrategies { get; set; }
        public DbSet<MentalHealthProfessional> MentalHealthProfessionals { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Article> Articles { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure User -> MentalHealthAssessment relationship
            modelBuilder.Entity<MentalHealthAssessment>()
                .HasOne(a => a.User)
                .WithMany(u => u.Assessments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            // Configure User -> ChatMessage relationship
            modelBuilder.Entity<ChatMessage>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Configure unique index on Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
