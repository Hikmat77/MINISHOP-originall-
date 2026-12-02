using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<bool> AddCategoryAsync(Category category);
    Task<bool> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(int id);
    Task<Category?> GetCategoryAsync(int id);
    Task<PagedResult<Category>> GetCategoriesAsync(CategoryFilter filter);
    Task<List<Category>> GetCategoriesWithProductsAsync();
    Task<int> GetAmountOfCategoriesAsync();
    Task<bool> DeactivateCategoryAsync(int id);
}