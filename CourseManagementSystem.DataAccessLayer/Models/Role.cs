using CourseManagementSystem.DataAccessLayer.Models;
using System;
using System.Collections.Generic;

namespace CourseManagementSystem.DataAccessLayer.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}