using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly LibraryDbContext context;

        public CategoryService(LibraryDbContext context)
        {
            this.context = context;
        }

        public async Task<(IEnumerable<CategoryViewModel> Categories, int TotalCount)> GetAllCategoriesAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 1)
        {
            var query = context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Name.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();

            var categories = await query
                .OrderBy(c => c.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            var result = categories.Select(c => new CategoryViewModel
            {
                CategoryId = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive
            });

            return (result, totalCount);
        }

        public async Task<Category?> GetCategoryWithBooksAsync(int categoryId)
        {
            return await context.Categories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<CategoryViewModel?> GetCategoryByIdAsync(int id)
        {
            var category = await context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return null;
            return new CategoryViewModel
            {
                CategoryId = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };

        }

        public async Task<CategoryViewModel> CreateCategoryAsync(CategoryViewModel model)
        {
            var category = new Models.Category
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive
            };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            model.CategoryId = category.Id;
            return model;
        }

        public async Task<bool> UpdateCategoryAsync(int id, CategoryViewModel model)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return false;
            category.Name = model.Name;
            category.Description = model.Description;
            category.IsActive = model.IsActive;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return false;
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
