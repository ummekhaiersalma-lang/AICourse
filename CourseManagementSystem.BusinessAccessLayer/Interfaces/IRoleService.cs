using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.DTOs.Role;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface IRoleService
    {
        Task<ApiResponse<IEnumerable<RoleDto>>> GetAllAsync();
        Task<ApiResponse<RoleDto>> GetByIdAsync(int id);
        Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleDto dto);
        Task<ApiResponse<RoleDto>> UpdateAsync(int id, UpdateRoleDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);


    }
}
