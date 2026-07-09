using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> ValidateUserAsync(string userId, string password);
    Task<User> InsertUserAsync(UserCreateDto dto);

    Task<string> UpdateUserAsync(UserUpdateDto dto);

    Task<string> InsertUnitAsync(UnitMaster dto);

    Task<string> ModifyUnitAsync(UnitMaster dto);

    Task<string> InsertEmpAsync(EMPMasterDto dto);

    Task<string> ModifyEmpAsync(EmpUpdateDto dto);

    Task SaveOtpAsync(string userId, string email, string otp, DateTime expiry, int compId);
    Task<bool> VerifyOtpAsync(string email, string otp, int compId);
    Task UpdatePasswordAsync(string userId, string newPassword, int compId);
}
