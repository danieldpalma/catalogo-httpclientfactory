using CategoryMVC.Models;
using System.ComponentModel;

namespace CategoryMVC.Services;

public interface ICategoryService
{
    Task<IEnumerable<CategoryViewModel>> GetCategoriesAsync();
    Task<CategoryViewModel> GetCategoryByIdAsync(int id);
    Task<CategoryViewModel> CreateCategoryAsync(CategoryViewModel categoryVM);
    Task<bool> UpdateCategoryAsync(CategoryViewModel categoryVM, int id);
    Task<bool> DeleteCategoryAsync(int id);
}
