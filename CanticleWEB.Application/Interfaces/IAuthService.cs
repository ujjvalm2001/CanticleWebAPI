using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    string GenerateJwtToken(User users);

    Task<bool> SendForgotPasswordOtpAsync(string email, string userId, int compId);
    Task<bool> VerifyOtpAndResetPasswordAsync(ResetPasswordRequestDto request);
}
