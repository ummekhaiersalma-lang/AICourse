namespace CourseManagementSystem.BusinessAccessLayer.DTOs.Course
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string? CourseDescription { get; set; }
        public int? DurationHours { get; set; }
        public decimal? Price { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}