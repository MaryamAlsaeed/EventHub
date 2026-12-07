using System;
using System.Collections.Generic;
using System.Text;
using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configuration
{
    internal class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> o)
        {
            o.ToTable("OrganizerProfiles");
            o.HasKey(p => p.Id);

            o.Property(p => p.WebsiteUrl)
             .HasMaxLength(200);

            o.Property(p => p.LogoUrl)
             .HasMaxLength(250);

            o.HasOne(p => p.Organizer)
             .WithOne(org => org.Profile)
             .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);
            
        }
    }
}