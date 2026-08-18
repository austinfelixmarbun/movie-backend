using CineBookApplication.DTOs;

namespace CineBookApplication.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
