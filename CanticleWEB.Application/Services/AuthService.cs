using CanticleWEB.Application.Common;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using static CanticleWEB.Application.Common.Util;

namespace CanticleWEB.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;
    private readonly EmailHelper _emailHelper;

    public AuthService( IUserRepository userRepository, IOptions<JwtSettings> jwtSettings,ILogger<AuthService> logger, EmailHelper emailHelper)
    {
        _userRepository = userRepository;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
        _emailHelper = emailHelper;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        try
        {
            var user = await _userRepository.ValidateUserAsync(loginDto.UserId, loginDto.Password);

            if (user == null)
            {
                _logger.LogWarning($"Login failed for UserId: {loginDto.UserId}");
                throw new UnauthorizedAccessException("Invalid UserId or Password");
            }

            _logger.LogInformation($"User logged in successfully: {loginDto.UserId}");

            var token = GenerateJwtToken(user);

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return new LoginResponseDto
            {
                ID = user.ID,
                UserId = user.UserID,
                Username = user.FirstName,
                Email = user.Email,
                EmpCode= user.EmpCode,
                Status = user.Status,
                CompID = user.CompID,
                CompName=user.CompName,
                Token = token,
                ExpiresAt = expiresAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> CreateUserAsync(UserCreateDto dto)
    {
        try
        {
            var user = await _userRepository.InsertUserAsync(dto);
           // _logger.LogInformation($"User logged in successfully: {dto.UserId}");

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> UpdateUserAsync(UserUpdateDto dto)
    {
        try
        {
            var user = await _userRepository.UpdateUserAsync(dto);
            // _logger.LogInformation($"User logged in successfully: {dto.UserId}");

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> CreateUnitAsync(UnitMaster dto)
    {
        try
        {
            var user = await _userRepository.InsertUnitAsync(dto);
            

            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }


    public async Task<bool> UpdateUnitAsync(UnitMaster dto)
    {
        try
        {
            var user = await _userRepository.ModifyUnitAsync(dto);


            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }


    public async Task<bool> CreateEmpAsync(EMPMasterDto dto)
    {
        try
        {
            var user = await _userRepository.InsertEmpAsync(dto);


            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> UpdateEmpAsync(EmpUpdateDto dto)
    {
        try
        {
            var user = await _userRepository.ModifyEmpAsync(dto);


            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            throw;
        }
    }


    public string GenerateJwtToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim( ClaimTypes.NameIdentifier,user.ID.ToString(), ClaimValueTypes.Integer),
            new Claim("userId", user.UserID),                         //  UserID
            new Claim("compId", user.CompID.ToString()),
             new Claim("userRole", user.UserRole.ToString()),  // company ID
            new Claim(ClaimTypes.Name, user.FirstName),             // username
            new Claim(ClaimTypes.Email, user.Email),                // email
            new Claim("iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<bool> SendForgotPasswordOtpAsync(string email, string userId, int compid)
    {

        string otp = new Random().Next(100000, 999999).ToString();

        await _userRepository.SaveOtpAsync( userId,email, otp, DateTime.Now.AddMinutes(10), compid);

        await _emailHelper.SendOtpAsync(email, otp);

        return true;
    }
    public async Task<bool> VerifyOtpAndResetPasswordAsync(ResetPasswordRequestDto request)
    {
        bool isValidOtp = await _userRepository.VerifyOtpAsync(request.Email, request.Otp, request.CompanyId);
        if (!isValidOtp) return false;

        await _userRepository.UpdatePasswordAsync(request.UserID, request.NewPassword,request.CompanyId);
        return true;
    }

    
}
