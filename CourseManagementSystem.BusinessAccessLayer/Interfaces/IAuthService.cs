using CourseManagementSystem.BusinessAccessLayer.DTOs.Auth;
using CourseManagementSystem.BusinessAccessLayer.Common;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequest);
        Task<ApiResponse<LoginResponseDto>> RegisterAsync(RegisterRequestDto registerRequest);
    }
}