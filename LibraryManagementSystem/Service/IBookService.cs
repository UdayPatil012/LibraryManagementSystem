using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;

namespace LibraryManagementSystem.Service
{
    public interface IBookService
    {
        Task<(IEnumerable<Book> Books, int TotalCount)> GetAllBooksAsync(string searchterm, int pagenumber, int pagesize,int categoryid);
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> CreateBookAsync(BookViewModel model);
        Task<bool> UpdateBookAsync(int id, BookViewModel model);
        Task<bool> DeleteBookAsync(int id);

        Task<BookDetailsViewModel> GetBookDetailsWithBorrowInfoAsync(int bookId);
    }
}
