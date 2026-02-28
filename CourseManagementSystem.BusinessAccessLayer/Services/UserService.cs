using CourseManagementSystem.BusinessAccessLayer.DTOs.User;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.Helpers;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            var userDtos = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                RoleId = u.RoleId,
                RoleName = u.Role.RoleName,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });

            return ApiResponse<IEnumerable<UserDto>>.SuccessResponse(userDtos, "Users retrieved successfully");
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            var userDto = new UserDto
            {
                UserId = user.UserId,
                RoleId = user.RoleId,
                RoleName = user.Role.RoleName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return ApiResponse<UserDto>.SuccessResponse(userDto, "User retrieved successfully");
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto createUserDto)
        {
            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(createUserDto.Email))
            {
                return ApiResponse<UserDto>.ErrorResponse("Email already exists");
            }

            // Check if role exists
            var role = await _roleRepository.GetRoleByIdAsync(createUserDto.RoleId);
            if (role == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("Role not found");
            }

            // Hash password
            var passwordHash = PasswordHelper.HashPassword(createUserDto.Password);

            var user = new User
            {
                RoleId = createUserDto.RoleId,
                FullName = createUserDto.Name,
                Email = createUserDto.Email,
                PasswordHash = passwordHash,
                Phone = createUserDto.Phone,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var createdUser = await _userRepository.CreateUserAsync(user);

            var userDto = new UserDto
            {
                UserId = createdUser.UserId,
                RoleId = createdUser.RoleId,
                RoleName = createdUser.Role.RoleName,
                FullName = createdUser.FullName,
                Email = createdUser.Email,
                Phone = createdUser.Phone,
                IsActive = createdUser.IsActive,
                CreatedAt = createdUser.CreatedAt
            };

            return ApiResponse<UserDto>.SuccessResponse(userDto, "User created successfully");
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(int userId, UpdateUserDto updateUserDto)
        {
            // Check if user exists
            if (!await _userRepository.UserExistsAsync(userId))
            {
                return ApiResponse<UserDto>.ErrorResponse("User not found");
            }

            // Check if email already exists (excluding current user)
            if (await _userRepository.EmailExistsAsync(updateUserDto.Email, userId))
            {
                return ApiResponse<UserDto>.ErrorResponse("Email already exists");
            }

            // Check if role exists
            var role = await _roleRepository.GetRoleByIdAsync(updateUserDto.RoleId);
            if (role == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("Role not found");
            }

            var user = new User
            {
                UserId = userId,
                RoleId = updateUserDto.RoleId,
                FullName = updateUserDto.FullName,
                Email = updateUserDto.Email,
                Phone = updateUserDto.Phone,
                IsActive = updateUserDto.IsActive
            };

            // Hash password if provided
            if (!string.IsNullOrEmpty(updateUserDto.Password))
            {
                user.PasswordHash = PasswordHelper.HashPassword(updateUserDto.Password);
            }

            var updatedUser = await _userRepository.UpdateUserAsync(user);

            if (updatedUser == null)
            {
                return ApiResponse<UserDto>.ErrorResponse("Failed to update user");
            }

            var userDto = new UserDto
            {
                UserId = updatedUser.UserId,
                RoleId = updatedUser.RoleId,
                RoleName = updatedUser.Role.RoleName,
                FullName = updatedUser.FullName,
                Email = updatedUser.Email,
                Phone = updatedUser.Phone,
                IsActive = updatedUser.IsActive,
                CreatedAt = updatedUser.CreatedAt
            };

            return ApiResponse<UserDto>.SuccessResponse(userDto, "User updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(int userId)
        {
            // Check if user exists
            if (!await _userRepository.UserExistsAsync(userId))
            {
                return ApiResponse<bool>.ErrorResponse("User not found");
            }

            var result = await _userRepository.DeleteUserAsync(userId);

            if (!result)
            {
                return ApiResponse<bool>.ErrorResponse("Failed to delete user");
            }

            return ApiResponse<bool>.SuccessResponse(true, "User deleted successfully");
        }
    }
}