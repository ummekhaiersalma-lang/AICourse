using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(User user);
        Task<User?> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> UserExistsAsync(int userId);
        Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
    }
}