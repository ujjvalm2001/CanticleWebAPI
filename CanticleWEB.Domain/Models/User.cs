namespace CanticleWEB.Domain.Models;

public class User
{
    public int ID { get; set; }
    public string UserID { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string EmpCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CompID { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Status { get; set; } =string.Empty;
    public string CompName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}
