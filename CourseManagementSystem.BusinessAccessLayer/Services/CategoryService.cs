using CourseManagementSystem.BusinessAccessLayer.DTOs.Category;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Interfaces;
using CourseManagementSystem.DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CourseManagementSystem.BusinessAccessLayer.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();

            var categoryDtos = categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            });

            return ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(categoryDtos, "Categories retrieved successfully");
        }

        public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetCategoryByIdAsync(categoryId);

            if (category == null)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");
            }

            var categoryDto = new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };

            return ApiResponse<CategoryDto>.SuccessResponse(categoryDto, "Category retrieved successfully");
        }

        public async Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            // Check if category name already exists
            if (await _categoryRepository.CategoryNameExistsAsync(createCategoryDto.CategoryName))
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category name already exists");
            }

            var category = new Category
            {
                CategoryName = createCategoryDto.CategoryName,
                Description = createCategoryDto.Description,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var createdCategory = await _categoryRepository.CreateCategoryAsync(category);

            var categoryDto = new CategoryDto
            {
                CategoryId = createdCategory.CategoryId,
                CategoryName = createdCategory.CategoryName,
                Description = createdCategory.Description,
                IsActive = createdCategory.IsActive,
                CreatedAt = createdCategory.CreatedAt
            };

            return ApiResponse<CategoryDto>.SuccessResponse(categoryDto, "Category created successfully");
        }

        public async Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto)
        {
            // Check if category exists
            if (!await _categoryRepository.CategoryExistsAsync(categoryId))
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category not found");
            }

            // Check if category name already exists (excluding current category)
            if (await _categoryRepository.CategoryNameExistsAsync(updateCategoryDto.CategoryName, categoryId))
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Category name already exists");
            }

            var category = new Category
            {
                CategoryId = categoryId,
                CategoryName = updateCategoryDto.CategoryName,
                Description = updateCategoryDto.Description,
                IsActive = updateCategoryDto.IsActive
            };

            var updatedCategory = await _categoryRepository.UpdateCategoryAsync(category);

            if (updatedCategory == null)
            {
                return ApiResponse<CategoryDto>.ErrorResponse("Failed to update category");
            }

            var categoryDto = new CategoryDto
            {
                CategoryId = updatedCategory.CategoryId,
                CategoryName = updatedCategory.CategoryName,
                Description = updatedCategory.Description,
                IsActive = updatedCategory.IsActive,
                CreatedAt = updatedCategory.CreatedAt
            };

            return ApiResponse<CategoryDto>.SuccessResponse(categoryDto, "Category updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int categoryId)
        {
            // Check if category exists
            if (!await _categoryRepository.CategoryExistsAsync(categoryId))
            {
                return ApiResponse<bool>.ErrorResponse("Category not found");
            }

            var result = await _categoryRepository.DeleteCategoryAsync(categoryId);

            if (!result)
            {
                return ApiResponse<bool>.ErrorResponse("Failed to delete category");
            }

            return ApiResponse<bool>.SuccessResponse(true, "Category deleted successfully");
        }
    }
}