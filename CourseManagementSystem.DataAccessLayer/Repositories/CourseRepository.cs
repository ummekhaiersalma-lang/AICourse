using CourseManagementSystem.DataAccessLayer.Data;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Include(c => c.Category)
                .Where(c => c.IsActive)
                .OrderBy(c => c.CourseTitle)
                .ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);
        }

        public async Task<IEnumerable<Course>> GetCoursesByCategoryAsync(int categoryId)
        {
            return await _context.Courses
                .Include(c => c.Category)
                .Where(c => c.CategoryId == categoryId && c.IsActive)
                .OrderBy(c => c.CourseTitle)
                .ToListAsync();
        }

        public async Task<Course> CreateCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            // Load the category navigation property
            await _context.Entry(course).Reference(c => c.Category).LoadAsync();

            return course;
        }

        public async Task<Course?> UpdateCourseAsync(Course course)
        {
            var existingCourse = await _context.Courses.FindAsync(course.CourseId);
            if (existingCourse == null)
                return null;

            existingCourse.CategoryId = course.CategoryId;
            existingCourse.CourseTitle = course.CourseTitle;
            existingCourse.CourseDescription = course.CourseDescription;
            existingCourse.DurationHours = course.DurationHours;
            existingCourse.Price = course.Price;
            existingCourse.IsActive = course.IsActive;

            await _context.SaveChangesAsync();

            // Load the category navigation property
            await _context.Entry(existingCourse).Reference(c => c.Category).LoadAsync();

            return existingCourse;
        }

        public async Task<bool> DeleteCourseAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CourseExistsAsync(int courseId)
        {
            return await _context.Courses.AnyAsync(c => c.CourseId == courseId);
        }
    }
}