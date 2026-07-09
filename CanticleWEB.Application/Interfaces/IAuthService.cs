using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    Task<bool> CreateUserAsync(UserCreateDto dto);

    Task<bool> UpdateUserAsync(UserUpdateDto dto);

    Task<bool> CreateUnitAsync(UnitMaster dto);

    Task<bool> UpdateUnitAsync(UnitMaster dto);

    Task<bool> CreateEmpAsync(EMPMasterDto dto);

    Task<bool> UpdateEmpAsync(EmpUpdateDto dto);


    string GenerateJwtToken(User users);

    Task<bool> SendForgotPasswordOtpAsync(string email, string userId, int compId);
    Task<bool> VerifyOtpAndResetPasswordAsync(ResetPasswordRequestDto request);
}
