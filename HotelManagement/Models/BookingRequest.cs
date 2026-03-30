namespace HotelManagement.Models
{
    public class BookingRequest
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public int RoomId { get; set; }
        public int NumRooms { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public string? CouponCode { get; set; }
    }
}
