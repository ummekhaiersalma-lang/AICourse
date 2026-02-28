using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Interfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(int roleId);
        Task<Role?> GetRoleByNameAsync(string roleName);
    }
}