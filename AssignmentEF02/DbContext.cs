using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentEF02
{
    using AssignmentEF02.Configuration;
    using AssignmentEF02.Models;
    using Microsoft.EntityFrameworkCore;


    public class AppDbContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> Profiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrganizerProfileConfig());
            modelBuilder.ApplyConfiguration(new BadgeConfig());
            modelBuilder.ApplyConfiguration(new EventConfig());

          
            modelBuilder.Entity<Attendee>()
                .OwnsOne(a => a.Address);
        }
    }
}

