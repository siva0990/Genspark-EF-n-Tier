using Microsoft.EntityFrameworkCore;
using NotificationSystem.Models;

namespace NotificationSystem.DataAccessLayer.Contexts
{
    public class NotificationContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=ep-cool-mountain-ap1sj0ej-pooler.c-7.us-east-1.aws.neon.tech;Username=neondb_owner;Password=npg_5y4tOqQvCdLb;Database=neondb;SSL Mode=Require;Trust Server Certificate=true");
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Email).IsRequired();
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.SentDate).HasColumnType("timestamp without time zone");

                entity.HasOne<User>()
                    .WithMany(u => u.NotificationHistory)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
