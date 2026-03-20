using MentalHealthSupportSystem.Models.Entities;
using MentalHealthSupportSystem.Models.ViewModels;

namespace MentalHealthSupportSystem.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterUserAsync(RegisterViewModel model);
        Task<User?> LoginUserAsync(LoginViewModel model);
        Task<User?> GetUserByIdAsync(int userId);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
