using CourseManagementSystem.BusinessAccessLayer.DTOs.Enrollment;
using CourseManagementSystem.BusinessAccessLayer.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface IEnrollmentService
    {
        Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetAllEnrollmentsAsync();
        Task<ApiResponse<EnrollmentDto>> GetEnrollmentByIdAsync(int enrollmentId);
        Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetEnrollmentsByUserIdAsync(int userId);
        Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetEnrollmentsByCourseIdAsync(int courseId);
        Task<ApiResponse<EnrollmentDto>> CreateEnrollmentAsync(CreateEnrollmentDto createEnrollmentDto);
        Task<ApiResponse<bool>> DeleteEnrollmentAsync(int enrollmentId);
    }
}