using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task<bool> AddProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<Product?> GetProductAsync(int id);
    Task<PagedResult<Product>> GetProductsAsync(ProductFilter filter);
    Task<PagedResult<Product>> GetProductsByCategoryAsync(int categoryId, ProductFilter filter);
    Task<bool> DeactivateProductAsync(int id);
    Task<int> GetAmountOfProductsAsync();
    Task<int> GetAmountOfProductsByCategoryAsync(int categoryId);
    Task<decimal> GetMinPriceOfProductByCategoryAsync(int categoryId);
    Task<decimal> GetMaxPriceOfProductByCategoryAsync(int categoryId);
    Task<decimal> GetAveragePriceOfProductByCategoryAsync(int categoryId);
    Task<decimal> GetTotalPriceOfProductsAsync();
}   