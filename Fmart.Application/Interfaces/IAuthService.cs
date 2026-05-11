using Fmart.Application.Common;
using Fmart.Application.DTOs.Auth;
using Fmart.Application.DTOs.User;

namespace Fmart.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}

public interface IUserService
{
    Task<ApiResponse<UserDto>> GetProfileAsync(int userId);
    Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    Task<ApiResponse<List<UserDto>>> GetAllUsersAsync();
    Task<ApiResponse<string>> UpdateUserRoleAsync(int userId, UpdateUserRoleDto dto);
    Task<ApiResponse<string>> DeleteUserAsync(int userId);
    Task<ApiResponse<string>> ToggleUserStatusAsync(int userId);
}
