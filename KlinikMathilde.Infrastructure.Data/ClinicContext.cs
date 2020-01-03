using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikMathilde.Infrastructure.Data
{
    public class ClinicContext : DbContext
    {
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<WebpageSection> WebpageSections { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Workday> Workdays { get; set; }
        public DbSet<WorkBreak> WorkBreaks { get; set; }

        public ClinicContext(DbContextOptions<ClinicContext> opt) : base(opt)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // When deleting an user - it's information on the bookings will be set to null
            modelBuilder.Entity<Booking>().HasOne(o => o.User)
             .WithMany(c => c.Bookings)
             .OnDelete(DeleteBehavior.SetNull);

            // When deleting a category - all treatments with the given one will be set to null
            modelBuilder.Entity<Treatment>().HasOne(o => o.Category)
            .WithMany(c => c.Treatments).OnDelete(DeleteBehavior.SetNull);

            // When deleting a workday - all related workbreaks will be deleted as well
            modelBuilder.Entity<Workday>().HasMany(o => o.Breaks)
            .WithOne(c => c.Workday).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WebpageSection>().HasKey(k => new { k.Section });
            // Setting up many-to-many 
            modelBuilder.Entity<BookingLine>().HasKey(fp => new { fp.TreatmentId, fp.BookingId });
        }
    }
}
