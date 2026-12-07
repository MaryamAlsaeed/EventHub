using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub.DB_Context
{
    internal class EventHubDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
            modelBuilder.Entity<Badge>(badge =>
            {
                badge.HasKey(b => b.Id);

                badge.Property(b => b.BadgeNumber).IsRequired().HasMaxLength(50);
                badge.HasIndex(b => b.BadgeNumber).IsUnique();

                badge.Property(b => b.IssuedDate).IsRequired();

                badge.Property(b => b.Tier)
                     .IsRequired()
                     .HasConversion<string>()     
                     .HasMaxLength(20);

                badge.HasOne(b => b.Attendee)
                     .WithOne(a => a.Badge)
                     .HasForeignKey<Badge>(b => b.AttendeeId)
                     .IsRequired()
                     .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
