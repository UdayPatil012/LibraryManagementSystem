using LibraryManagementSystem.Data;
using LibraryManagementSystem.Service;
using LibraryManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService bookservice;
        private const int pagesize = 4;

        public BooksController(IBookService bookservice)
        {
            this.bookservice = bookservice;
        }

        public async Task<IActionResult> Index(string? searchterm, int selectedcategory, int pagesize = 5)
        {
            var (book, totalbook) = await bookservice.GetAllBooksAsync(searchterm, 1, pagesize, selectedcategory);

            var model = new BookListViewModel
            {
                selectedCategoryId = selectedcategory,
                SearchTerm = searchterm,
                PageNumber = 1,
                TotalPages = (int)Math.Ceiling(totalbook / (double)pagesize)
            };
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var book = await bookservice.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var model = new BookDetailsViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate,
                Publisher = book.Publisher,
                Quantity = book.Quantity,
                NumberOfPages = book.NumberOfPages,
                Language = book.Language,
                Description = book.Description,
                CategoryName = book.Category.Name,
                IsActive = book.IsActive
            };
            return View(model);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
               return View(model);
            }
            await bookservice.CreateBookAsync(model);
            TempData["SuccessMessage"] = $"Book '{model.BookId}' Created SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await bookservice.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var model = new BookViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate,
                Publisher = book.Publisher,
                Quantity = book.Quantity,
                NumberOfPages = book.NumberOfPages,
                Language = book.Language,
                Description = book.Description,
                CategoryId = book.CategoryId,
                IsActive = book.IsActive
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(BookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var book= await bookservice.GetBookByIdAsync(model.BookId);

            if(book==null)
            {
                return NotFound();
            }

            await bookservice.UpdateBookAsync(pagesize, model);
            TempData["SuccessMessage"] = $"Book '{model.BookId}' Updated SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var book = await bookservice.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            await bookservice.DeleteBookAsync(id);
            TempData["SuccessMessage"] = $"Book '{book.Title}' Deleted SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult>DeleteConfirmed(int id)
        {
            var book = await bookservice.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
           return View(book);
        }
    }
}
