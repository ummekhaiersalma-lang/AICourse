using CourseManagementSystem.BusinessAccessLayer.DTOs.User;
using CourseManagementSystem.BusinessAccessLayer.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync();
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId);
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int userId, UpdateUserDto updateUserDto);
        Task<ApiResponse<bool>> DeleteUserAsync(int userId);
    }
}