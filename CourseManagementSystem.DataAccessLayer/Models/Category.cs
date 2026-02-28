using CourseManagementSystem.DataAccessLayer.Models;
using System;
using System.Collections.Generic;

namespace CourseManagementSystem.DataAccessLayer.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}