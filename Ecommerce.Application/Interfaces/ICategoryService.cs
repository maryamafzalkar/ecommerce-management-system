
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetCategoriesAsync();

    Task<CategoryDto> CreateCategoryAsync(string name);

    Task<CategoryDto?> UpdateCategoryAsync(int id, string name);

    Task<bool> DeleteCategoryAsync(int id);
}
