using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.DTOs.Category;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;

namespace CourseManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoryService.GetAllCategoriesAsync();
            return Ok(ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(result.Data!));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(result.Message));
            }

            return Ok(ApiResponse<CategoryDto>.SuccessResponse(result.Data!));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var result = await _categoryService.CreateCategoryAsync(dto);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(result.Message, result.Errors));
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.CategoryId },
                ApiResponse<CategoryDto>.SuccessResponse(result.Data, result.Message));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var result = await _categoryService.UpdateCategoryAsync(id, dto);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(result.Message, result.Errors));
            }

            return Ok(ApiResponse<CategoryDto>.SuccessResponse(result.Data!, result.Message));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(result.Message));
            }

            return Ok(ApiResponse<bool>.SuccessResponse(true, result.Message));
        }
    }
}