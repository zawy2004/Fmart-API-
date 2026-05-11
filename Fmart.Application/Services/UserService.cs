using Fmart.Application.Common;
using Fmart.Application.DTOs.User;
using Fmart.Application.Interfaces;

namespace Fmart.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<UserDto>> GetProfileAsync(int userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<UserDto>.ErrorResponse("User not found.");

        return ApiResponse<UserDto>.SuccessResponse(MapToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<UserDto>.ErrorResponse("User not found.");

        if (dto.FullName != null) user.FullName = dto.FullName;
        if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;
        if (dto.Address != null) user.Address = dto.Address;
        if (dto.DateOfBirth.HasValue) user.DateOfBirth = dto.DateOfBirth;
        if (dto.Gender.HasValue) user.Gender = dto.Gender;
        if (dto.ProfileImageUrl != null) user.ProfileImageUrl = dto.ProfileImageUrl;
        if (dto.StudentID != null) user.StudentID = dto.StudentID;
        if (dto.Department != null) user.Department = dto.Department;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<UserDto>.SuccessResponse(MapToDto(user), "Profile updated.");
    }

    public async Task<ApiResponse<List<UserDto>>> GetAllUsersAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        var dtos = users.Select(MapToDto).ToList();
        return ApiResponse<List<UserDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<string>> UpdateUserRoleAsync(int userId, UpdateUserRoleDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.ErrorResponse("User not found.");

        var role = await _unitOfWork.Roles.GetByIdAsync(dto.RoleID);
        if (role == null)
            return ApiResponse<string>.ErrorResponse("Role not found.");

        user.RoleID = dto.RoleID;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Role updated.");
    }

    public async Task<ApiResponse<string>> DeleteUserAsync(int userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.ErrorResponse("User not found.");

        _unitOfWork.Users.Remove(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("User deleted.");
    }

    public async Task<ApiResponse<string>> ToggleUserStatusAsync(int userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.ErrorResponse("User not found.");

        user.IsActive = !user.IsActive;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse(user.IsActive ? "User activated." : "User deactivated.");
    }

    private static UserDto MapToDto(Domain.Entities.User user) => new()
    {
        UserID = user.UserID,
        Username = user.Username,
        Email = user.Email,
        FullName = user.FullName,
        PhoneNumber = user.PhoneNumber,
        Address = user.Address,
        DateOfBirth = user.DateOfBirth,
        Gender = user.Gender?.ToString(),
        Role = user.Role?.RoleName ?? string.Empty,
        IsActive = user.IsActive,
        CreatedDate = user.CreatedDate,
        ProfileImageUrl = user.ProfileImageUrl,
        StudentID = user.StudentID,
        Department = user.Department
    };
}
