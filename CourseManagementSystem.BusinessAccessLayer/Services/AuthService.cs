using CourseManagementSystem.BusinessAccessLayer.DTOs.Auth;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.Helpers;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequest)
        {
            // Find user by email
            var user = await _userRepository.GetUserByEmailAsync(loginRequest.Email);

            if (user == null)
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid email or password");
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse("User account is deactivated");
            }

            // Verify password
            if (!PasswordHelper.VerifyPassword(loginRequest.Password, user.PasswordHash))
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid email or password");
            }

            // Generate JWT token
            var token = _jwtHelper.GenerateToken(user.UserId, user.Email, user.Role.RoleName);

            var response = new LoginResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                RoleName = user.Role.RoleName,
                Token = token
            };

            return ApiResponse<LoginResponseDto>.SuccessResponse(response, "Login successful");
        }

        public async Task<ApiResponse<LoginResponseDto>> RegisterAsync(RegisterRequestDto registerRequest)
        {
            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(registerRequest.Email))
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse("Email already exists");
            }

            // Get role by name
            var role = await _roleRepository.GetRoleByNameAsync(registerRequest.RoleName);
            if (role == null)
            {
                return ApiResponse<LoginResponseDto>.ErrorResponse("Invalid role name");
            }

            // Hash password
            var passwordHash = PasswordHelper.HashPassword(registerRequest.Password);

            // Create new user
            var newUser = new User
            {
                RoleId = role.RoleId,
                FullName = registerRequest.FullName,
                Email = registerRequest.Email,
                PasswordHash = passwordHash,
                Phone = registerRequest.Phone,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var createdUser = await _userRepository.CreateUserAsync(newUser);

            // Generate JWT token
            var token = _jwtHelper.GenerateToken(createdUser.UserId, createdUser.Email, createdUser.Role.RoleName);

            var response = new LoginResponseDto
            {
                UserId = createdUser.UserId,
                FullName = createdUser.FullName,
                Email = createdUser.Email,
                RoleName = createdUser.Role.RoleName,
                Token = token
            };

            return ApiResponse<LoginResponseDto>.SuccessResponse(response, "Registration successful");
        }
    }
}