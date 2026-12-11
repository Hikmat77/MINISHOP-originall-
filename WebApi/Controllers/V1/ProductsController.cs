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
public class ProductsController(
    IProductService productService,
    ILogger<ProductsController> logger) : ControllerBase
{
    private readonly IProductService _service = productService;
    private readonly ILogger<ProductsController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> AddProduct(CreateProductDto dto)
    {
        _logger.LogInformation("POST api/Products {date}", DateTime.UtcNow);
        return ToActionResult(await _service.AddProductAsync(dto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto dto)
    {
        _logger.LogInformation("PUT api/Products/{id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.UpdateProductAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("DELETE api/Products?id={id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.DeleteProductAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateProduct(int id)
    {
        _logger.LogInformation("PATCH api/Products/{id}/deactivate {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.DeactivateProductAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        _logger.LogInformation("GET api/Products/{id} {date}", id, DateTime.UtcNow);
        return ToActionResult(await _service.GetProductAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilter filter)
    {
        _logger.LogInformation("GET api/Products {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetProductsAsync(filter));
    }

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<IActionResult> GetProductsByCategory(int categoryId, [FromQuery] ProductFilter filter)
    {
        _logger.LogInformation("GET api/Products/by-category/{categoryId} {date}", categoryId, DateTime.UtcNow);
        return ToActionResult(await _service.GetProductsByCategoryAsync(categoryId, filter));
    }

    [HttpGet("amount")]
    public async Task<IActionResult> GetAmountOfProducts()
    {
        _logger.LogInformation("GET api/Products/amount {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetAmountOfProductsAsync());
    }

    [HttpGet("amount/{categoryId:int}")]
    public async Task<IActionResult> GetAmountOfProductsByCategory(int categoryId)
    {
        _logger.LogInformation("GET api/Products/amount/{categoryId} {date}", categoryId, DateTime.UtcNow);
        return ToActionResult(await _service.GetAmountOfProductsByCategoryAsync(categoryId));
    }

    [HttpGet("min-price/{categoryId:int}")]
    public async Task<IActionResult> GetMinPrice(int categoryId)
    {
        _logger.LogInformation("GET api/Products/min-price/{categoryId} {date}", categoryId, DateTime.UtcNow);
        return ToActionResult(await _service.GetMinPriceOfProductByCategoryAsync(categoryId));
    }

    [HttpGet("max-price/{categoryId:int}")]
    public async Task<IActionResult> GetMaxPrice(int categoryId)
    {
        _logger.LogInformation("GET api/Products/max-price/{categoryId} {date}", categoryId, DateTime.UtcNow);
        return ToActionResult(await _service.GetMaxPriceOfProductByCategoryAsync(categoryId));
    }

    [HttpGet("average-price/{categoryId:int}")]
    public async Task<IActionResult> GetAveragePrice(int categoryId)
    {
        _logger.LogInformation("GET api/Products/average-price/{categoryId} {date}", categoryId, DateTime.UtcNow);
        return ToActionResult(await _service.GetAveragePriceOfProductByCategoryAsync(categoryId));
    }

    [HttpGet("total-price")]
    public async Task<IActionResult> GetTotalPrice()
    {
        _logger.LogInformation("GET api/Products/total-price {date}", DateTime.UtcNow);
        return ToActionResult(await _service.GetTotalPriceOfProductsAsync());
    }

    private IActionResult ToActionResult<T>(ApiResponse<T> response)
    {
        return StatusCode((int)response.StatusCode, response);
    }
}
