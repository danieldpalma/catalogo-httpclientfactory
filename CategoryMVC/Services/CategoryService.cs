using CategoryMVC.Models;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace CategoryMVC.Services;

public class CategoryService : ICategoryService
{
    private const string apiEndpoint = "/api/1/categories/";
    private readonly JsonSerializerOptions _options;
    private readonly IHttpClientFactory _factory;

    private CategoryViewModel categoryVM;
    private IEnumerable<CategoryViewModel> categoriesVM;

    public CategoryService(IHttpClientFactory factory)
    {
        _factory = factory;
        _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<IEnumerable<CategoryViewModel>> GetCategoriesAsync()
    {
        var client = _factory.CreateClient("CategoriesApi");
        using var response = await client.GetAsync(apiEndpoint);
        if (response.IsSuccessStatusCode)
        {
            var apiResponse = await response.Content.ReadAsStreamAsync();
            IEnumerable<CategoryViewModel>? categories = await JsonSerializer
                .DeserializeAsync<IEnumerable<CategoryViewModel>>(apiResponse, _options);
            categoriesVM = categories!;
        }
        else
        {
            return null;
        }

        return categoriesVM;
    }

    public async Task<CategoryViewModel> GetCategoryByIdAsync(int id)
    {
        var client = _factory.CreateClient("CategoriesApi");
        using var response = await client.GetAsync(apiEndpoint + id);
        if (response.IsSuccessStatusCode)
        {
            var apiResponse = await response.Content.ReadAsStreamAsync();
            CategoryViewModel? category = await JsonSerializer
                .DeserializeAsync<CategoryViewModel>(apiResponse, _options);
            categoryVM = category!;
        }
        else
        {
            return null;
        }

        return categoryVM;
    }

    public async Task<CategoryViewModel> CreateCategoryAsync(CategoryViewModel categoryVM)
    {
        var client = _factory.CreateClient("CategoriesApi");
        var category = JsonSerializer.Serialize(categoryVM);
        StringContent content = new(category, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(apiEndpoint, content);
        if (response.IsSuccessStatusCode)
        {
            var apiResponse = await response.Content.ReadAsStreamAsync();
            CategoryViewModel? categoryViewModel = await JsonSerializer.DeserializeAsync<CategoryViewModel>(apiResponse, _options);
            categoryVM = categoryViewModel!;
        }
        else
        {
            return null;
        }
        return categoryVM;
    }

    public async Task<bool> UpdateCategoryAsync(CategoryViewModel categoryVM, int id)
    {
        var client = _factory.CreateClient("CategoriesApi");
        using var response = await client.PutAsJsonAsync(apiEndpoint + id, categoriesVM);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var client = _factory.CreateClient("CategoriesApi");
        using var response = await client.DeleteAsync(apiEndpoint + id);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
