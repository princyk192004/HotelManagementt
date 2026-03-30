using Microsoft.EntityFrameworkCore;
using HotelManagement.Models.Entities;

namespace HotelManagement.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(LuxeHotelsDbContext context)
        {
            // Seed Hotels if not already present
            if (!await context.Hotels.AnyAsync())
            {
                var hotels = new List<Hotel>
                {
                    // Madurai (3)
                    new Hotel { Name = "Heritage Palace Madurai", Location = "Madurai", ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Temple City Residency", Location = "Madurai", ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Venkateswara Grand", Location = "Madurai", ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?auto=format&fit=crop&q=80&w=800" },
                    
                    // Kodaikanal (3)
                    new Hotel { Name = "Kodaikanal Hill Resort", Location = "Kodaikanal", ImageUrl = "https://images.unsplash.com/photo-1445019980597-93fa8acb246c?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Silver Cascade Lodge", Location = "Kodaikanal", ImageUrl = "https://images.unsplash.com/photo-1470770841072-f978cf4d019e?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Mist Valley Cottages", Location = "Kodaikanal", ImageUrl = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?auto=format&fit=crop&q=80&w=800" },

                    // Dindigul (3)
                    new Hotel { Name = "Dindigul Grand Palace", Location = "Dindigul", ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Royal Rock Garden", Location = "Dindigul", ImageUrl = "https://images.unsplash.com/photo-1555854816-809d28f9a215?auto=format&fit=crop&q=80&w=800" },
                    new Hotel { Name = "Highway Haven Suites", Location = "Dindigul", ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4df85b?auto=format&fit=crop&q=80&w=800" }
                };

                await context.Hotels.AddRangeAsync(hotels);
                await context.SaveChangesAsync();

                // Seed Rooms for each hotel
                foreach (var hotel in hotels)
                {
                    var rooms = new List<Room>
                    {
                        new Room { HotelId = hotel.Id, Type = "Standard Deluxe", Price = 3500 },
                        new Room { HotelId = hotel.Id, Type = "Premier Suite", Price = 7500 }
                    };
                    await context.Rooms.AddRangeAsync(rooms);
                }
                await context.SaveChangesAsync();
            }

            // Seed Coupons
            if (!await context.Coupons.AnyAsync())
            {
                var coupons = new List<Coupon>
                {
                    new Coupon { Code = "WELCOME10", DiscountPercent = 10, ExpiryDate = DateTime.Now.AddMonths(1) },
                    new Coupon { Code = "FLAT500", FlatAmount = 500, ExpiryDate = DateTime.Now.AddMonths(1) },
                    new Coupon { Code = "HACKATHON", DiscountPercent = 50, ExpiryDate = DateTime.Now.AddMonths(2) },
                    new Coupon { Code = "EXPIRED", DiscountPercent = 20, ExpiryDate = DateTime.Now.AddDays(-1) }
                };
                await context.Coupons.AddRangeAsync(coupons);
                await context.SaveChangesAsync();
            }
        }
    }
}
