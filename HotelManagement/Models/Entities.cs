using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Models.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsFirstTime { get; set; } = true;
        
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }

    public class Hotel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Location { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public double Rating { get; set; } = 4.5;
        
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }

    public class Room
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int HotelId { get; set; }
        [ForeignKey("HotelId")]
        public Hotel? Hotel { get; set; }

        [Required]
        public string Type { get; set; } = string.Empty;
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string Amenities { get; set; } = "WiFi, AC, Breakfast";
    }

    public class Booking
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public int RoomId { get; set; }
        [ForeignKey("RoomId")]
        public Room? Room { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Required]
        public string ReservationId { get; set; } = string.Empty;
        
        [Required]
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled
        
        public string? CouponCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Coupon
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Code { get; set; } = string.Empty;
        
        public int? DiscountPercent { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? FlatAmount { get; set; }
        
        public bool IsActive { get; set; } = true;
        [Required]
        public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.AddMonths(1);
    }
}
