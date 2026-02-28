using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync();
        Task<Enrollment?> GetEnrollmentByIdAsync(int enrollmentId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByUserIdAsync(int userId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId);
        Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment);
        Task<bool> DeleteEnrollmentAsync(int enrollmentId);
        Task<bool> EnrollmentExistsAsync(int userId, int courseId);
    }
}