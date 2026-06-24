using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> ValidateUserAsync(string userId, string password);

    Task SaveOtpAsync(string userId, string email, string otp, DateTime expiry, int compId);
    Task<bool> VerifyOtpAsync(string email, string otp, int compId);
    Task UpdatePasswordAsync(string userId, string newPassword, int compId);
}
