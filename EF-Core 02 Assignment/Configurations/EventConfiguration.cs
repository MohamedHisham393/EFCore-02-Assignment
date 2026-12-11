using EF_Core_02_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02_Assignment.Configurations 
{
    internal class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.
                HasKey(d => d.Id);

            builder.
                Property(d => d.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.
                Property(d => d.Description)
                .IsRequired();



            builder.HasOne(e => e.Organizer).WithMany(d => d.Events).HasForeignKey(n => n.OrganizerId);
                
                
                
        }
    }
}
