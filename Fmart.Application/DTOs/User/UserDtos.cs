using Fmart.Domain.Enums;

namespace Fmart.Application.DTOs.User;

public class UserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? StudentID { get; set; }
    public string? Department { get; set; }
}

public class UpdateProfileDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? StudentID { get; set; }
    public string? Department { get; set; }
}

public class UpdateUserRoleDto
{
    public int RoleID { get; set; }
}
