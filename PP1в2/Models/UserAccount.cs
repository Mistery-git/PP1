namespace PP1b2.Models;

public class UserAccount
{
    public int UserId { get; set; }
    public int EmployeeId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

