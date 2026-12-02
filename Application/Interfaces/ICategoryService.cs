using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<bool>> AddCategoryAsync(CreateCategoryDto dto);
    Task<ApiResponse<bool>> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
    Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id);
    Task<ApiResponse<PagedResponse<CategoryDto>>> GetCategoriesAsync(CategoryFilter filter);
    Task<ApiResponse<bool>> DeactivateCategoryAsync(int id);

    Task<ApiResponse<int>> GetAmountOfCategoriesAsync();
    Task<ApiResponse<List<CategoryWithProducts>>> GetCategoriesWithProductsAsync();
}
