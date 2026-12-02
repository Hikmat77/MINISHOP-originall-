using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(AppDbContext appDbContext) : IProductRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (product is null)
        {
            return false;
        }

        _context.Products.Remove(product);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && x.Category.IsActive);
    }

    public async Task<PagedResult<Product>> GetProductsAsync(ProductFilter filter)
    {
        return await GetPagedProductsAsync(BuildProductQuery(filter), filter);
    }

    public async Task<PagedResult<Product>> GetProductsByCategoryAsync(int categoryId, ProductFilter filter)
    {
        var query = BuildProductQuery(filter).Where(x => x.CategoryId == categoryId);
        return await GetPagedProductsAsync(query, filter);
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var existingProduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == product.Id && x.IsActive);
        if (existingProduct is null)
        {
            return false;
        }

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.CategoryId = product.CategoryId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetAmountOfProductsAsync()
    {
        return await _context.Products.CountAsync(x => x.IsActive && x.Category.IsActive);
    }

    public async Task<int> GetAmountOfProductsByCategoryAsync(int categoryId)
    {
        return await _context.Products.CountAsync(x =>
            x.CategoryId == categoryId && x.IsActive && x.Category.IsActive);
    }

    public async Task<decimal> GetMinPriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .Where(x => x.CategoryId == categoryId && x.IsActive && x.Category.IsActive)
            .MinAsync(x => (decimal?)x.Price) ?? 0m;
    }

    public async Task<decimal> GetMaxPriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .Where(x => x.CategoryId == categoryId && x.IsActive && x.Category.IsActive)
            .MaxAsync(x => (decimal?)x.Price) ?? 0m;
    }

    public async Task<decimal> GetAveragePriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .Where(x => x.CategoryId == categoryId && x.IsActive && x.Category.IsActive)
            .AverageAsync(x => (decimal?)x.Price) ?? 0m;
    }

    public async Task<decimal> GetTotalPriceOfProductsAsync()
    {
        return await _context.Products
            .Where(x => x.IsActive && x.Category.IsActive)
            .SumAsync(x => (decimal?)x.Price) ?? 0m;
    }

    public async Task<bool> DeactivateProductAsync(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive && x.Category.IsActive);
        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    private IQueryable<Product> BuildProductQuery(ProductFilter filter)
    {
        var query = _context.Products
            .AsNoTracking()
            .Where(x => x.Category.IsActive && x.IsActive == (filter.IsActive ?? true));

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Name, $"%{name}%"));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x => x.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        return query;
    }

    private static async Task<PagedResult<Product>> GetPagedProductsAsync(
        IQueryable<Product> query,
        ProductFilter filter)
    {
        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Product>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }
}
