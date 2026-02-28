using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CourseManagementSystem.BusinessAccessLayer.Common;
using CourseManagementSystem.BusinessAccessLayer.DTOs.Role;
using CourseManagementSystem.BusinessAccessLayer.Interfaces;

namespace CourseManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _roleService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<RoleDto>>.SuccessResponse(result.Data!));
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _roleService.GetByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(result.Message));
            }

            return Ok(ApiResponse<RoleDto>.SuccessResponse(result.Data!));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var result = await _roleService.CreateAsync(dto);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(result.Message, result.Errors));
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id },
                ApiResponse<RoleDto>.SuccessResponse(result.Data, result.Message));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var result = await _roleService.UpdateAsync(id, dto);

            if (!result.Success)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(result.Message, result.Errors));
            }

            return Ok(ApiResponse<RoleDto>.SuccessResponse(result.Data!, result.Message));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _roleService.DeleteAsync(id);

            if (!result.Success)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(result.Message));
            }

            return Ok(ApiResponse<bool>.SuccessResponse(true, result.Message));
        }
    }
}