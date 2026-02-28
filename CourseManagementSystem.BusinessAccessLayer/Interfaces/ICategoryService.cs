using CourseManagementSystem.BusinessAccessLayer.DTOs.Category;
using CourseManagementSystem.BusinessAccessLayer.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
        Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int categoryId);
        Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
        Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto);
        Task<ApiResponse<bool>> DeleteCategoryAsync(int categoryId);
    }
}