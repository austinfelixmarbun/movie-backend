using CineBookApplication.DTOs;

namespace CineBookApplication.Services
{
    public interface IScheduleService
    {
        Task<List<ScheduleResponse>> GetAllAsync();
        Task<ScheduleResponse?> GetByIdAsync(long id);
    }
}
