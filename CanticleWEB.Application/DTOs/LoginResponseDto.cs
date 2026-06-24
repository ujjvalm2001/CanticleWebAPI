using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CanticleWEB.Application.DTOs;

public class LoginResponseDto
{
    public int ID { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmpCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CompName { get; set; } = string.Empty;
    public int CompID { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class ForgotPasswordRequestDto
{
    [Required(ErrorMessage = "EmailID is required.")]
    public string Email { get; set; } = string.Empty;
    public string  UserId { get; set; }
    [Required(ErrorMessage = "CompanyId is required.")]
    public int CompanyId { get; set; }
}

public class ResetPasswordRequestDto
{
    public string  UserID { get; set; }
    [Required(ErrorMessage = "EmailID is required.")]
    public string Email { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    [Required(ErrorMessage = "CompanyId is required.")]
    public int CompanyId { get; set; }
}

