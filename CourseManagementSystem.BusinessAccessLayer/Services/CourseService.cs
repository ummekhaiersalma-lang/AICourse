using CourseManagementSystem.BusinessAccessLayer.DTOs.Course;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICategoryRepository _categoryRepository;

        public CourseService(ICourseRepository courseRepository, ICategoryRepository categoryRepository)
        {
            _courseRepository = courseRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ApiResponse<IEnumerable<CourseDto>>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllCoursesAsync();

            var courseDtos = courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.CategoryName,
                CourseTitle = c.CourseTitle,
                CourseDescription = c.CourseDescription,
                DurationHours = c.DurationHours,
                Price = c.Price,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            });

            return ApiResponse<IEnumerable<CourseDto>>.SuccessResponse(courseDtos, "Courses retrieved successfully");
        }

        public async Task<ApiResponse<CourseDto>> GetCourseByIdAsync(int courseId)
        {
            var course = await _courseRepository.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                return ApiResponse<CourseDto>.ErrorResponse("Course not found");
            }

            var courseDto = new CourseDto
            {
                CourseId = course.CourseId,
                CategoryId = course.CategoryId,
                CategoryName = course.Category.CategoryName,
                CourseTitle = course.CourseTitle,
                CourseDescription = course.CourseDescription,
                DurationHours = course.DurationHours,
                Price = course.Price,
                IsActive = course.IsActive,
                CreatedAt = course.CreatedAt
            };

            return ApiResponse<CourseDto>.SuccessResponse(courseDto, "Course retrieved successfully");
        }

        public async Task<ApiResponse<IEnumerable<CourseDto>>> GetCoursesByCategoryAsync(int categoryId)
        {
            // Check if category exists
            if (!await _categoryRepository.CategoryExistsAsync(categoryId))
            {
                return ApiResponse<IEnumerable<CourseDto>>.ErrorResponse("Category not found");
            }

            var courses = await _courseRepository.GetCoursesByCategoryAsync(categoryId);

            var courseDtos = courses.Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.CategoryName,
                CourseTitle = c.CourseTitle,
                CourseDescription = c.CourseDescription,
                DurationHours = c.DurationHours,
                Price = c.Price,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            });

            return ApiResponse<IEnumerable<CourseDto>>.SuccessResponse(courseDtos, "Courses retrieved successfully");
        }

        public async Task<ApiResponse<CourseDto>> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            // Check if category exists
            if (!await _categoryRepository.CategoryExistsAsync(createCourseDto.CategoryId))
            {
                return ApiResponse<CourseDto>.ErrorResponse("Category not found");
            }

            var course = new Course
            {
                CategoryId = createCourseDto.CategoryId,
                CourseTitle = createCourseDto.CourseTitle,
                CourseDescription = createCourseDto.CourseDescription,
                DurationHours = createCourseDto.DurationHours,
                Price = createCourseDto.Price,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var createdCourse = await _courseRepository.CreateCourseAsync(course);

            var courseDto = new CourseDto
            {
                CourseId = createdCourse.CourseId,
                CategoryId = createdCourse.CategoryId,
                CategoryName = createdCourse.Category.CategoryName,
                CourseTitle = createdCourse.CourseTitle,
                CourseDescription = createdCourse.CourseDescription,
                DurationHours = createdCourse.DurationHours,
                Price = createdCourse.Price,
                IsActive = createdCourse.IsActive,
                CreatedAt = createdCourse.CreatedAt
            };

            return ApiResponse<CourseDto>.SuccessResponse(courseDto, "Course created successfully");
        }

        public async Task<ApiResponse<CourseDto>> UpdateCourseAsync(int courseId, UpdateCourseDto updateCourseDto)
        {
            // Check if course exists
            if (!await _courseRepository.CourseExistsAsync(courseId))
            {
                return ApiResponse<CourseDto>.ErrorResponse("Course not found");
            }

            // Check if category exists
            if (!await _categoryRepository.CategoryExistsAsync(updateCourseDto.CategoryId))
            {
                return ApiResponse<CourseDto>.ErrorResponse("Category not found");
            }

            var course = new Course
            {
                CourseId = courseId,
                CategoryId = updateCourseDto.CategoryId,
                CourseTitle = updateCourseDto.CourseTitle,
                CourseDescription = updateCourseDto.CourseDescription,
                DurationHours = updateCourseDto.DurationHours,
                Price = updateCourseDto.Price,
                IsActive = updateCourseDto.IsActive
            };

            var updatedCourse = await _courseRepository.UpdateCourseAsync(course);

            if (updatedCourse == null)
            {
                return ApiResponse<CourseDto>.ErrorResponse("Failed to update course");
            }

            var courseDto = new CourseDto
            {
                CourseId = updatedCourse.CourseId,
                CategoryId = updatedCourse.CategoryId,
                CategoryName = updatedCourse.Category.CategoryName,
                CourseTitle = updatedCourse.CourseTitle,
                CourseDescription = updatedCourse.CourseDescription,
                DurationHours = updatedCourse.DurationHours,
                Price = updatedCourse.Price,
                IsActive = updatedCourse.IsActive,
                CreatedAt = updatedCourse.CreatedAt
            };

            return ApiResponse<CourseDto>.SuccessResponse(courseDto, "Course updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteCourseAsync(int courseId)
        {
            // Check if course exists
            if (!await _courseRepository.CourseExistsAsync(courseId))
            {
                return ApiResponse<bool>.ErrorResponse("Course not found");
            }

            var result = await _courseRepository.DeleteCourseAsync(courseId);

            if (!result)
            {
                return ApiResponse<bool>.ErrorResponse("Failed to delete course");
            }

            return ApiResponse<bool>.SuccessResponse(true, "Course deleted successfully");
        }
    }
}