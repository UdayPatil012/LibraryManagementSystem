using LibraryManagementSystem.Service;
using LibraryManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService categoryService;
        private const int pagesize = 4;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? searchterm, int pagenumber = 1, int pagesize = 5)
        {
            var (categories, totalcategories) = await categoryService.GetAllCategoriesAsync(searchterm, pagenumber, pagesize);

            var model = new CategoryListViewModel
            {
                Categories = categories,
                SearchTerm = searchterm,
                PageNumber = pagenumber,
                TotalPages = (int)Math.Ceiling(totalcategories / (double)pagesize)
            };
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var category = await categoryService.GetCategoryWithBooksAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryDetailsViewModel
            {
                CategoryId = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,

                Books = category.Books?.Select(b => new BookViewModel
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublishedDate = b.PublishedDate,
                    Quantity = b.Quantity,
                }).ToList() ?? new List<BookViewModel>()

            };
            return View(model);
        }

        //GET: Categories/Create

        public IActionResult Create()
        {
            return View(new CategoryViewModel());
        }

        //POST:Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await categoryService.CreateCategoryAsync(model);

            TempData["SuccessMessage"] = $"Category '{model.Name}' Created SuccessFully";
            return RedirectToAction(nameof(Index));

        }

        //GET: Categories/Edit/5

        public async Task<IActionResult> Edit(int id)
        {
            var category = await categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
            };

            return View(model);
        }


        //Post: Categories/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            await categoryService.DeleteCategoryAsync(id);
            TempData["SuccessMessage"] = $"Category '{category.Name} deleted Successfully'";
            return RedirectToAction(nameof(Index));
        }
    }
}
