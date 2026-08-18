using CineBookApplication.Models;

namespace CineBookApplication.Services
{
    public interface ISeatService
    {
        Task<List<Seat>> GetByScheduleIdAsync(long scheduleId);
    }
}
