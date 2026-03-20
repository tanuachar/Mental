using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;
using MentalHealthSupportSystem.Models.Entities;
using MentalHealthSupportSystem.Models.ViewModels;

namespace MentalHealthSupportSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly MentalHealthDbContext _context;

        public AuthService(MentalHealthDbContext context)
        {
            _context = context;
        }

        public async Task<User?> RegisterUserAsync(RegisterViewModel model)
        {
            try
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (existingUser != null)
                    return null;

                var user = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    PasswordHash = HashPassword(model.Password),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch
            {
                return null;
            }
        }

        public async Task<User?> LoginUserAsync(LoginViewModel model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user != null && VerifyPassword(model.Password, user.PasswordHash))
                return user;

            return null;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
