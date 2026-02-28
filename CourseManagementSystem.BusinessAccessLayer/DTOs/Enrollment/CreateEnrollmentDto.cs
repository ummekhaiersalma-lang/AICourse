using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.BusinessAccessLayer.DTOs.Enrollment
{
    public class CreateEnrollmentDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Course ID is required")]
        public int CourseId { get; set; }
    }
}