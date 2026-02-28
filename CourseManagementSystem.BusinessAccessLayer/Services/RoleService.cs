using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.DTOs.Role;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class RoleService : IRoleService
    {
        public async Task<ApiResponse<IEnumerable<RoleDto>>> GetAllAsync()
        {
            return ApiResponse<IEnumerable<RoleDto>>.SuccessResponse(new List<RoleDto>());
        }

        public async Task<ApiResponse<RoleDto>> GetByIdAsync(int id)
        {
            return ApiResponse<RoleDto>.ErrorResponse("Not implemented yet");
        }

        public async Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleDto dto)
        {
            return ApiResponse<RoleDto>.ErrorResponse("Not implemented yet");
        }

        public async Task<ApiResponse<RoleDto>> UpdateAsync(int id, UpdateRoleDto dto)
        {
            return ApiResponse<RoleDto>.ErrorResponse("Not implemented yet");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            return ApiResponse<bool>.ErrorResponse("Not implemented yet");
        }
    }



}
