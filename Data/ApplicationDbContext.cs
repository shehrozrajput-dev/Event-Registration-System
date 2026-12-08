using Evebt_Registration_System.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Evebt_Registration_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<UserEvents> UserEvents { get; set; }

        public DbSet<EventRegistration> UserRegistrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // EventRegistration - Event Relationship
            modelBuilder.Entity<EventRegistration>()
                .HasOne(er => er.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(er => er.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // EventRegistration - ApplicationUser Relationship
            modelBuilder.Entity<EventRegistration>()
                .HasOne(er => er.ApplicationUser)
                .WithMany()
                .HasForeignKey(er => er.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate registration
            modelBuilder.Entity<EventRegistration>()
                .HasIndex(er => new { er.UserId, er.EventId })
                .IsUnique().HasFilter("[Status] = 'Confirmed'");

        }
    }
}
