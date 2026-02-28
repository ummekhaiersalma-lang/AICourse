using CourseManagementSystem.BusinessAccessLayer.DTOs.Enrollment;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICourseRepository _courseRepository;

        public EnrollmentService(
            IEnrollmentRepository enrollmentRepository,
            IUserRepository userRepository,
            ICourseRepository courseRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _userRepository = userRepository;
            _courseRepository = courseRepository;
        }

        public async Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetAllEnrollmentsAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllEnrollmentsAsync();

            var enrollmentDtos = enrollments.Select(e => new EnrollmentDto
            {
                EnrollmentId = e.EnrollmentId,
                UserId = e.UserId,
                UserFullName = e.User.FullName,
                UserEmail = e.User.Email,
                CourseId = e.CourseId,
                CourseTitle = e.Course.CourseTitle,
                CategoryName = e.Course.Category.CategoryName,
                EnrollmentDate = e.EnrollmentDate,
                Status = e.Status
            });

            return ApiResponse<IEnumerable<EnrollmentDto>>.SuccessResponse(enrollmentDtos, "Enrollments retrieved successfully");
        }

        public async Task<ApiResponse<EnrollmentDto>> GetEnrollmentByIdAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentByIdAsync(enrollmentId);

            if (enrollment == null)
            {
                return ApiResponse<EnrollmentDto>.ErrorResponse("Enrollment not found");
            }

            var enrollmentDto = new EnrollmentDto
            {
                EnrollmentId = enrollment.EnrollmentId,
                UserId = enrollment.UserId,
                UserFullName = enrollment.User.FullName,
                UserEmail = enrollment.User.Email,
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course.CourseTitle,
                CategoryName = enrollment.Course.Category.CategoryName,
                EnrollmentDate = enrollment.EnrollmentDate,
                Status = enrollment.Status
            };

            return ApiResponse<EnrollmentDto>.SuccessResponse(enrollmentDto, "Enrollment retrieved successfully");
        }

        public async Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetEnrollmentsByUserIdAsync(int userId)
        {
            // Check if user exists
            if (!await _userRepository.UserExistsAsync(userId))
            {
                return ApiResponse<IEnumerable<EnrollmentDto>>.ErrorResponse("User not found");
            }

            var enrollments = await _enrollmentRepository.GetEnrollmentsByUserIdAsync(userId);

            var enrollmentDtos = enrollments.Select(e => new EnrollmentDto
            {
                EnrollmentId = e.EnrollmentId,
                UserId = e.UserId,
                UserFullName = e.User.FullName,
                UserEmail = e.User.Email,
                CourseId = e.CourseId,
                CourseTitle = e.Course.CourseTitle,
                CategoryName = e.Course.Category.CategoryName,
                EnrollmentDate = e.EnrollmentDate,
                Status = e.Status
            });

            return ApiResponse<IEnumerable<EnrollmentDto>>.SuccessResponse(enrollmentDtos, "Enrollments retrieved successfully");
        }

        public async Task<ApiResponse<IEnumerable<EnrollmentDto>>> GetEnrollmentsByCourseIdAsync(int courseId)
        {
            // Check if course exists
            if (!await _courseRepository.CourseExistsAsync(courseId))
            {
                return ApiResponse<IEnumerable<EnrollmentDto>>.ErrorResponse("Course not found");
            }

            var enrollments = await _enrollmentRepository.GetEnrollmentsByCourseIdAsync(courseId);

            var enrollmentDtos = enrollments.Select(e => new EnrollmentDto
            {
                EnrollmentId = e.EnrollmentId,
                UserId = e.UserId,
                UserFullName = e.User.FullName,
                UserEmail = e.User.Email,
                CourseId = e.CourseId,
                CourseTitle = e.Course.CourseTitle,
                CategoryName = e.Course.Category.CategoryName,
                EnrollmentDate = e.EnrollmentDate,
                Status = e.Status
            });

            return ApiResponse<IEnumerable<EnrollmentDto>>.SuccessResponse(enrollmentDtos, "Enrollments retrieved successfully");
        }

        public async Task<ApiResponse<EnrollmentDto>> CreateEnrollmentAsync(CreateEnrollmentDto createEnrollmentDto)
        {
            // Check if user exists
            if (!await _userRepository.UserExistsAsync(createEnrollmentDto.UserId))
            {
                return ApiResponse<EnrollmentDto>.ErrorResponse("User not found");
            }

            // Check if course exists
            if (!await _courseRepository.CourseExistsAsync(createEnrollmentDto.CourseId))
            {
                return ApiResponse<EnrollmentDto>.ErrorResponse("Course not found");
            }

            // Check if enrollment already exists
            if (await _enrollmentRepository.EnrollmentExistsAsync(createEnrollmentDto.UserId, createEnrollmentDto.CourseId))
            {
                return ApiResponse<EnrollmentDto>.ErrorResponse("User is already enrolled in this course");
            }

            var enrollment = new Enrollment
            {
                UserId = createEnrollmentDto.UserId,
                CourseId = createEnrollmentDto.CourseId,
                EnrollmentDate = DateTime.Now,
                Status = "Enrolled"
            };

            var createdEnrollment = await _enrollmentRepository.CreateEnrollmentAsync(enrollment);

            var enrollmentDto = new EnrollmentDto
            {
                EnrollmentId = createdEnrollment.EnrollmentId,
                UserId = createdEnrollment.UserId,
                UserFullName = createdEnrollment.User.FullName,
                UserEmail = createdEnrollment.User.Email,
                CourseId = createdEnrollment.CourseId,
                CourseTitle = createdEnrollment.Course.CourseTitle,
                CategoryName = createdEnrollment.Course.Category.CategoryName,
                EnrollmentDate = createdEnrollment.EnrollmentDate,
                Status = createdEnrollment.Status
            };

            return ApiResponse<EnrollmentDto>.SuccessResponse(enrollmentDto, "Enrollment created successfully");
        }

        public async Task<ApiResponse<bool>> DeleteEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null)
            {
                return ApiResponse<bool>.ErrorResponse("Enrollment not found");
            }

            var result = await _enrollmentRepository.DeleteEnrollmentAsync(enrollmentId);

            if (!result)
            {
                return ApiResponse<bool>.ErrorResponse("Failed to delete enrollment");
            }

            return ApiResponse<bool>.SuccessResponse(true, "Enrollment deleted successfully");
        }
    }
}