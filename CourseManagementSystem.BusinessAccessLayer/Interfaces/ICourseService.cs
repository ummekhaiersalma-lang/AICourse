using CourseManagementSystem.BusinessAccessLayer.DTOs.Course;
using CourseManagementSystem.BusinessAccessLayer.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface ICourseService
    {
        Task<ApiResponse<IEnumerable<CourseDto>>> GetAllCoursesAsync();
        Task<ApiResponse<CourseDto>> GetCourseByIdAsync(int courseId);
        Task<ApiResponse<IEnumerable<CourseDto>>> GetCoursesByCategoryAsync(int categoryId);
        Task<ApiResponse<CourseDto>> CreateCourseAsync(CreateCourseDto createCourseDto);
        Task<ApiResponse<CourseDto>> UpdateCourseAsync(int courseId, UpdateCourseDto updateCourseDto);
        Task<ApiResponse<bool>> DeleteCourseAsync(int courseId);
    }
}