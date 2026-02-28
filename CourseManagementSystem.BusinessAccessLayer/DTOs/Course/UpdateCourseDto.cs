using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.BusinessAccessLayer.DTOs.Course
{
    public class UpdateCourseDto
    {
        [Required(ErrorMessage = "Category ID is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Course title is required")]
        [StringLength(200, ErrorMessage = "Course title cannot exceed 200 characters")]
        public string CourseTitle { get; set; } = string.Empty;

        public string? CourseDescription { get; set; }

        [Range(1, 10000, ErrorMessage = "Duration must be between 1 and 10000 hours")]
        public int? DurationHours { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Price must be between 0 and 999999.99")]
        public decimal? Price { get; set; }

        public bool IsActive { get; set; } = true;
    }
}