using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(AppDbContext appDbContext) : ICategoryRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddCategoryAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
        {
            return false;
        }

        _context.Categories.Remove(category);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetAmountOfCategoriesAsync()
    {
        return await _context.Categories.CountAsync(x => x.IsActive);
    }

    public async Task<PagedResult<Category>> GetCategoriesAsync(CategoryFilter filter)
    {
        var query = _context.Categories
            .AsNoTracking()
            .Where(x => x.IsActive == (filter.IsActive ?? true));

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Name, $"%{name}%"));
        }

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Category>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<Category>> GetCategoriesWithProductsAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Include(x => x.Products.Where(product => product.IsActive))
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        return await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
    }

    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        var existingCategory = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == category.Id && x.IsActive);
        if (existingCategory is null)
        {
            return false;
        }

        existingCategory.Name = category.Name;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateCategoryAsync(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (category is null)
        {
            return false;
        }

        category.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}