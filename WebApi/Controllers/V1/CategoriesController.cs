using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class CategoriesController(
    ICategoryService categoryService,
    ILogger<CategoriesController> logger) : ControllerBase
{
    private readonly ICategoryService _service = categoryService;
    private readonly ILogger<CategoriesController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> AddCategory(CreateCategoryDto dto)
    {
        _logger.LogInformation("POST api/Categories {date}", DateTime.UtcNow);
        return ToActionResult(await _service.AddCategoryAsync(dto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, UpdateCategoryDto dto)
    {
        _logger.LogInformation("PUT api/Categories/{id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.UpdateCategoryAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        _logger.LogInformation("DELETE api/Categories?id={id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.DeleteCategoryAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateCategory(int id)
    {
        _logger.LogInformation("PATCH api/Categories/{id}/deactivate {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.DeactivateCategoryAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        _logger.LogInformation("GET api/Categories/{id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.GetCategoryAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories([FromQuery] CategoryFilter filter)
    {
        _logger.LogInformation("GET api/Categories {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetCategoriesAsync(filter));
    }

    [HttpGet("amount")]
    public async Task<IActionResult> GetAmountOfCategories()
    {
        _logger.LogInformation("GET api/Categories/amount {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetAmountOfCategoriesAsync());
    }

    [HttpGet("categories-with-products")]
    public async Task<IActionResult> GetCategoriesWithProducts()
    {
        _logger.LogInformation("GET api/Categories/categories-with-products {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetCategoriesWithProductsAsync());
    }

    private IActionResult ToActionResult<T>(ApiResponse<T> response)
    {
        return StatusCode((int)response.StatusCode, response);
    }
}
