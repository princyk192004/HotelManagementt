using HotelManagement.Models;

namespace HotelManagement.Data
{
    public static class DataStore
    {
        public static List<Hotel> Hotels = new List<Hotel>
        {
            // Madurai (3)
            new Hotel { Id = 1, Name = "Heritage Palace Madurai", Location = "Madurai" },
            new Hotel { Id = 4, Name = "Temple City Residency", Location = "Madurai" },
            new Hotel { Id = 6, Name = "Venkateswara Grand", Location = "Madurai" },
            
            // Kodaikanal (3)
            new Hotel { Id = 2, Name = "Kodaikanal Hill Resort", Location = "Kodaikanal" },
            new Hotel { Id = 5, Name = "Silver Cascade Lodge", Location = "Kodaikanal" },
            new Hotel { Id = 7, Name = "Mist Valley Cottages", Location = "Kodaikanal" },

            // Dindigul (3)
            new Hotel { Id = 3, Name = "Dindigul Grand Palace", Location = "Dindigul" },
            new Hotel { Id = 8, Name = "Royal Rock Garden", Location = "Dindigul" },
            new Hotel { Id = 9, Name = "Highway Haven Suites", Location = "Dindigul" }
        };

        public static List<Room> Rooms = new List<Room>
        {
            // Madurai (Hotel 1, 4, 6)
            new Room { Id = 101, HotelId = 1, Type = "Heritage Deluxe", Price = 4500 },
            new Room { Id = 102, HotelId = 1, Type = "Royal Suite", Price = 8500 },
            new Room { Id = 401, HotelId = 4, Type = "Comfort Double", Price = 2500 },
            new Room { Id = 402, HotelId = 4, Type = "Family Room", Price = 3800 },
            new Room { Id = 601, HotelId = 6, Type = "Business Standard", Price = 2200 },
            new Room { Id = 602, HotelId = 6, Type = "Premier Studio", Price = 4200 },
            
            // Kodaikanal (Hotel 2, 5, 7)
            new Room { Id = 201, HotelId = 2, Type = "Mountain View Cabin", Price = 7200 },
            new Room { Id = 202, HotelId = 2, Type = "Valley Peak Suite", Price = 12000 },
            new Room { Id = 501, HotelId = 5, Type = "Mist Suite", Price = 5500 },
            new Room { Id = 502, HotelId = 5, Type = "Pine Wood Cabin", Price = 4800 },
            new Room { Id = 701, HotelId = 7, Type = "Cottage Single", Price = 3500 },
            new Room { Id = 702, HotelId = 7, Type = "Cloud Walk Suite", Price = 7500 },

            // Dindigul (Hotel 3, 8, 9)
            new Room { Id = 301, HotelId = 3, Type = "Standard Business", Price = 3200 },
            new Room { Id = 302, HotelId = 3, Type = "Grand Presidential", Price = 9500 },
            new Room { Id = 801, HotelId = 8, Type = "Garden Room", Price = 2800 },
            new Room { Id = 802, HotelId = 8, Type = "Rock View Suite", Price = 5200 },
            new Room { Id = 901, HotelId = 9, Type = "Transit Pod", Price = 1800 },
            new Room { Id = 902, HotelId = 9, Type = "Traveler King", Price = 3100 }
        };

        public static List<User> Users = new List<User>();
        public static List<Booking> Bookings = new List<Booking>();
        private static int _nextBookingId = 1;

        public static string GenerateReservationId(int bookingId) => "#LXH-" + bookingId.ToString("D4");

        public static int GetNextBookingId() => _nextBookingId++;
    }
}
