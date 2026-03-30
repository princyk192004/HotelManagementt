using Microsoft.EntityFrameworkCore;
using HotelManagement.Models.Entities;

namespace HotelManagement.Data
{
    public class LuxeHotelsDbContext : DbContext
    {
        public LuxeHotelsDbContext(DbContextOptions<LuxeHotelsDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ensure unique emails
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Default values
            modelBuilder.Entity<Booking>()
                .Property(b => b.Status)
                .HasDefaultValue("Confirmed");

            modelBuilder.Entity<User>()
                .Property(u => u.IsFirstTime)
                .HasDefaultValue(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
