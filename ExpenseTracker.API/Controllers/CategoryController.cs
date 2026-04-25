using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO dto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            await _categoryService.CreateAsync(dto, userId);
            _logger.LogInformation("API called: Create Category");
            return Ok(new ApiResponse<string>(true,"Category created successfully",null));
        }
    }
}
