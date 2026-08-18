using CineBookApplication.DTOs;
using CineBookApplication.Models;

namespace CineBookApplication.Services
{
    public interface IBookingService
    {
        Task<Booking?> GetByIdAsync(long id);
        Task<List<Booking>> GetAllAsync(string? status, DateTime? date);
        Task<BookingDetailResponse?> CreateAsync(CreateBookingRequest request, long userId);
        Task<BookingDetailResponse?> UpdateAsync(long id, CreateBookingRequest request);
        Task<bool> CancelAsync(long id);
        BookingDetailResponse ToDetailResponse(Booking booking);

    }
}
