using Microsoft.EntityFrameworkCore;
using PracticeWork6.Models;

namespace PracticeWork6
{
    public class AppDbContext : DbContext
    {
        public DbSet<Owner> Owners { get; set; }

        public DbSet<RentalStatus> RentalStatuses { get; set; }

        public DbSet<RealEstateObject> RealEstateObjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=Oop_PW6_RealEstate;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RealEstateObject>()
                .Property(x => x.Area)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RealEstateObject>()
                .Property(x => x.MonthlyPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<RealEstateObject>()
                .HasOne(x => x.Owner)
                .WithMany(x => x.RealEstateObjects)
                .HasForeignKey(x => x.OwnerId);

            modelBuilder.Entity<RealEstateObject>()
                .HasOne(x => x.RentalStatus)
                .WithMany(x => x.RealEstateObjects)
                .HasForeignKey(x => x.RentalStatusId);
        }
    }
}