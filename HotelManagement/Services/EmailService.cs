using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using HotelManagement.Models;

namespace HotelManagement.Services
{
    public interface IEmailService
    {
        Task SendBookingConfirmation(BookingRequest booking, string reservationId);
    }

    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendBookingConfirmation(BookingRequest booking, string reservationId)
        {
            try
            {
                var smtpHost = _config["SmtpSettings:Host"] ?? "smtp.gmail.com";
                var smtpPortStr = _config["SmtpSettings:Port"] ?? "587";
                var smtpPort = int.TryParse(smtpPortStr, out var port) ? port : 587;
                var smtpUser = _config["SmtpSettings:Username"];
                var smtpPass = _config["SmtpSettings:Password"];

                if (string.IsNullOrEmpty(smtpUser) || string.IsNullOrEmpty(smtpPass))
                {
                    Console.WriteLine("SMTP credentials missing. Skipping email.");
                    return;
                }

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(smtpUser, "LuxeHotels Management"),
                        Subject = $"Your Booking Confirmation - {reservationId}",
                        Body = $@"
                        <h1>Booking Confirmed!</h1>
                        <p>Dear {booking.UserName},</p>
                        <p>Thank you for choosing LuxeHotels. Your reservation has been successfully processed.</p>
                        <div style='background: #f3f4f6; padding: 20px; border-radius: 8px;'>
                            <h3>Reservation Details</h3>
                            <p><strong>Reservation ID:</strong> {reservationId}</p>
                            <p><strong>Number of Rooms:</strong> {booking.NumRooms}</p>
                            <p><strong>Check-in:</strong> {booking.CheckIn}</p>
                            <p><strong>Check-out:</strong> {booking.CheckOut}</p>
                            <p><strong>Room ID:</strong> {booking.RoomId}</p>
                        </div>
                        <p>We look forward to welcoming you soon!</p>",
                        IsBodyHtml = true
                    };
                    if (!string.IsNullOrEmpty(booking.Email))
                    {
                        mailMessage.To.Add(booking.Email);
                    }

                    await client.SendMailAsync(mailMessage);
                    Console.WriteLine($"Email sent to {booking.Email} for reservation {reservationId}");
                }
            }
            catch (Exception ex)
            {
                // In a hackathon, we'll log the error and not crash the flow
                Console.WriteLine($"SMTP Error: {ex.Message}");
            }
        }
    }
}
