using LibraryManagementSystem.Service;
using LibraryManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBorrowService borrowService;
        private readonly IUserService userService;
        private readonly IBookService bookService;
        private const int pagesize = 4;

        public BorrowController(IBorrowService borrowService, IUserService userService, IBookService bookService)
        {
            this.borrowService = borrowService;
            this.userService = userService;
            this.bookService = bookService;
        }

        public async Task<IActionResult> Index(string? searchterm, int pagenumber = 1, int pagesize = 5)
        {

            var (borrowRecords, totalBorrowRecords) = await borrowService.GetBorrowRecords();
            var model = new BorrowRecordListViewModel
            {
                SearchTerm = searchterm,
                PageNumber = pagenumber,
                TotalPages = (int)Math.Ceiling(totalBorrowRecords / (double)pagesize)
            };
            return View(model);
        }

        public async Task<IActionResult> Borrow(int? bookid)
        {
            var book = await bookService.GetBookByIdAsync(bookid ?? 0);
            if (book == null || book.Quantity <= 0)
            {
                return NotFound();
            }
            var users = await userService.GetAllUsersAsync(null, 1, 100);
            var model = new BorrowViewModel
            {
                BookId = book.BookId,
                BookTitle = book.Title,
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Borrow(BorrowViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var borrow = await borrowService.BorrowBookAsync(model, null);
            TempData["SuccessMessage"] = $"Book '{model.BookId}' Borrowed SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Return(int id)
        {
            var borrowRecord = await borrowService.GetBorrowRecordByIdAsync(id);
            if (borrowRecord == null)
            {
                return NotFound();
            }
            var model = new BorrowRecordViewModel
            {
                BorrowRecordId = borrowRecord.BorrowRecordId,
                BookTitle = borrowRecord.Book.Title,
                UserFullName = borrowRecord.User.FullName,
                BorrowDate = borrowRecord.BorrowDate,
            };
            return View(model);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]


    }
}
