using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int courseId);
        Task<IEnumerable<Course>> GetCoursesByCategoryAsync(int categoryId);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course?> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int courseId);
        Task<bool> CourseExistsAsync(int courseId);
    }
}