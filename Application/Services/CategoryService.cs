using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository, IMemoryCache memoryCache) : ICategoryService
{
    private readonly IMemoryCache _cache = memoryCache;
    private readonly ICategoryRepository _repository = categoryRepository;

    public async Task<ApiResponse<bool>> AddCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category { Name = dto.Name.Trim() };
        await _repository.AddCategoryAsync(category);
        _cache.Remove(CacheKeys.Version);
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
    {
        var deleted = await _repository.DeleteCategoryAsync(id);
        _cache.Remove(CacheKeys.Version);
        return deleted
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Category not found.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id)
    {
        var category = await _repository.GetCategoryAsync(id);
        if (category is null)
        {
            return ApiResponse<CategoryDto>.FailureResponse("Category not found.", HttpStatusCode.NotFound);
        }

        return ApiResponse<CategoryDto>.SuccessResponse(ToCategoryDto(category), "Category with given id.");
    }

    public async Task<ApiResponse<PagedResponse<CategoryDto>>> GetCategoriesAsync(CategoryFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"category:getcategories:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var categories = await _repository.GetCategoriesAsync(filter);
            var response = new PagedResponse<CategoryDto>
            {
                Items = categories.Items.Select(ToCategoryDto).ToList(),
                PageNumber = categories.PageNumber,
                PageSize = categories.PageSize,
                TotalCount = categories.TotalCount,
                TotalPages = categories.TotalPages
            };

            return ApiResponse<PagedResponse<CategoryDto>>.SuccessResponse(response, "List of categories.");
        }))!;
    }

    public async Task<ApiResponse<bool>> DeactivateCategoryAsync(int id)
    {
        var deactivated = await _repository.DeactivateCategoryAsync(id);
        _cache.Remove(CacheKeys.Version);
        return deactivated
            ? ApiResponse<bool>.SuccessResponse(true, "Category deactivated.")
            : ApiResponse<bool>.FailureResponse("Category not found or already inactive.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<int>> GetAmountOfCategoriesAsync()
    {
        var amount = await _repository.GetAmountOfCategoriesAsync();
        return ApiResponse<int>.SuccessResponse(amount, "Amount of categories.");
    }

    public async Task<ApiResponse<List<CategoryWithProducts>>> GetCategoriesWithProductsAsync()
    {
        var categories = await _repository.GetCategoriesWithProductsAsync();
        var response = categories.Select(category => new CategoryWithProducts
        {
            Id = category.Id,
            Name = category.Name,
            IsActive = category.IsActive,
            Products = category.Products.Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                IsActive = product.IsActive
            }).ToList()
        }).ToList();

        return ApiResponse<List<CategoryWithProducts>>.SuccessResponse(
            response,
            "List of categories with products.");
    }

    public async Task<ApiResponse<bool>> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
    {
        var category = new Category
        {
            Id = id,
            Name = dto.Name.Trim()
        };

        var updated = await _repository.UpdateCategoryAsync(category);
        _cache.Remove(CacheKeys.Version);
        return updated
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Category not found.", HttpStatusCode.NotFound);
    }

    private static CategoryDto ToCategoryDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            IsActive = category.IsActive
        };
    }
}
