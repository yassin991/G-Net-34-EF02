using AssignmentEF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentEF02.Configuration
{
    public class EventConfig : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(e => e.Organizer)
                   .WithMany()
                   .HasForeignKey(e => e.OrganizerId);

            builder.HasOne(e => e.ParentEvent)
       .WithMany(e => e.Sessions)
       .HasForeignKey(e => e.ParentEventId)
       .OnDelete(DeleteBehavior.Restrict);

            builder.Property(e => e.CreatedAt)
       .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.UpdatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
