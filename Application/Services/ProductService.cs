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

public class ProductService(IProductRepository productRepository, IMemoryCache memoryCache) : IProductService
{
    private readonly IMemoryCache _cache = memoryCache;
    private readonly IProductRepository _repository = productRepository;

    public async Task<ApiResponse<bool>> AddProductAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        await _repository.AddProductAsync(product);
        _cache.Remove(CacheKeys.Version);
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
    {
        var deleted = await _repository.DeleteProductAsync(id);
        _cache.Remove(CacheKeys.Version);
        return deleted
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Product not found.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<ProductDto>> GetProductAsync(int id)
    {
        var product = await _repository.GetProductAsync(id);
        if (product is null)
        {
            return ApiResponse<ProductDto>.FailureResponse("Product not found.", HttpStatusCode.NotFound);
        }

        return ApiResponse<ProductDto>.SuccessResponse(ToProductDto(product), "Product with given id.");
    }

    public async Task<ApiResponse<PagedResponse<ProductDto>>> GetProductsAsync(ProductFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"product:getproducts:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var products = await _repository.GetProductsAsync(filter);
            return ApiResponse<PagedResponse<ProductDto>>.SuccessResponse(
                ToPagedResponse(products),
                "List of products.");
        }))!;
    }

    public async Task<ApiResponse<PagedResponse<ProductDto>>> GetProductsByCategoryAsync(
        int categoryId,
        ProductFilter filter)
    {
        var products = await _repository.GetProductsByCategoryAsync(categoryId, filter);
        return ApiResponse<PagedResponse<ProductDto>>.SuccessResponse(
            ToPagedResponse(products),
            "List of products by category.");
    }

    public async Task<ApiResponse<bool>> DeactivateProductAsync(int id)
    {
        var deactivated = await _repository.DeactivateProductAsync(id);
        _cache.Remove(CacheKeys.Version);
        return deactivated
            ? ApiResponse<bool>.SuccessResponse(true, "Product deactivated.")
            : ApiResponse<bool>.FailureResponse("Product not found or already inactive.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<int>> GetAmountOfProductsAsync()
    {
        var amount = await _repository.GetAmountOfProductsAsync();
        return ApiResponse<int>.SuccessResponse(amount, "Amount of products.");
    }

    public async Task<ApiResponse<int>> GetAmountOfProductsByCategoryAsync(int categoryId)
    {
        var amount = await _repository.GetAmountOfProductsByCategoryAsync(categoryId);
        return ApiResponse<int>.SuccessResponse(amount, "Amount of products by category.");
    }

    public async Task<ApiResponse<decimal>> GetMinPriceOfProductByCategoryAsync(int categoryId)
    {
        var price = await _repository.GetMinPriceOfProductByCategoryAsync(categoryId);
        return ApiResponse<decimal>.SuccessResponse(price, "Min price of product by category.");
    }

    public async Task<ApiResponse<decimal>> GetMaxPriceOfProductByCategoryAsync(int categoryId)
    {
        var price = await _repository.GetMaxPriceOfProductByCategoryAsync(categoryId);
        return ApiResponse<decimal>.SuccessResponse(price, "Max price of product by category.");
    }

    public async Task<ApiResponse<decimal>> GetAveragePriceOfProductByCategoryAsync(int categoryId)
    {
        var price = await _repository.GetAveragePriceOfProductByCategoryAsync(categoryId);
        return ApiResponse<decimal>.SuccessResponse(price, "Average price of product by category.");
    }

    public async Task<ApiResponse<decimal>> GetTotalPriceOfProductsAsync()
    {
        var price = await _repository.GetTotalPriceOfProductsAsync();
        return ApiResponse<decimal>.SuccessResponse(price, "Total price of products.");
    }

    public async Task<ApiResponse<bool>> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var product = new Product
        {
            Id = id,
            Name = dto.Name.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        var updated = await _repository.UpdateProductAsync(product);
        _cache.Remove(CacheKeys.Version);
        return updated
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Product not found.", HttpStatusCode.NotFound);
    }

    private static ProductDto ToProductDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId,
            IsActive = product.IsActive
        };
    }

    private static PagedResponse<ProductDto> ToPagedResponse(PagedResult<Product> result)
    {
        return new PagedResponse<ProductDto>
        {
            Items = result.Items.Select(ToProductDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }
}
