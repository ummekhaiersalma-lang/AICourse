using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CourseManagementSystem.DataAccessLayer.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int categoryId);
        Task<Category> CreateCategoryAsync(Category category);
        Task<Category?> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(int categoryId);
        Task<bool> CategoryExistsAsync(int categoryId);
        Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeCategoryId = null);
    }
}