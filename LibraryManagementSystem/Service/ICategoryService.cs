using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;

namespace LibraryManagementSystem.Service
{
    public interface ICategoryService
    {
        Task<(IEnumerable<CategoryViewModel> Categories, int TotalCount)> GetAllCategoriesAsync(string searchterm, int pagenumber, int pagesize);

        Task<Category?> GetCategoryWithBooksAsync(int categoryId);

        Task<CategoryViewModel?> GetCategoryByIdAsync(int id);

        Task<CategoryViewModel> CreateCategoryAsync(CategoryViewModel model);

        Task<bool> UpdateCategoryAsync(int id, CategoryViewModel model);

        Task<bool> DeleteCategoryAsync(int id);
    }
}
