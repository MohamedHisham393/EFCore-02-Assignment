using EF_Core_02_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02_Assignment.Configurations
{
    internal class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.Number)
                .IsUnique();

            builder.Property(x => x.Tier)
                .HasConversion<string>();

            builder.HasOne(x => x.Attendee).WithOne(d => d.Badge).HasForeignKey<Badge>(x => x.AttendeeId);
        }
    }
}
