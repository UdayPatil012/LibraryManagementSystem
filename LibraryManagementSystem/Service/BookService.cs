using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Service
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext context;

        public BookService(LibraryDbContext context)
        {
            this.context = context;
        }

        public async Task<(IEnumerable<Book> Books, int TotalCount)> GetAllBooksAsync(string searchterm, int pagenumber, int pagesize, int categoryId)
        {
            var query = context.Books
                .Include(b => b.Category)
                .Include(b => b.BorrowRecords.Where(br => br.ReturnDate == null))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchterm))
            {
                query = query.Where(b => b.Title.Contains(searchterm)
                || b.Author.Contains(searchterm)
                || b.ISBN.Contains(searchterm));

            }

            if (categoryId > 0)
            {
                query = query.Where(b => b.CategoryId == categoryId);
            }
            var totalcount = await query.CountAsync();

            var books = await query
                .OrderBy(b => b.Title)
                .Skip((pagenumber - 1) * pagesize)
                .Take(pagesize)
                .AsNoTracking()
                .ToListAsync();

            return (books, totalcount);

        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<Book> CreateBookAsync(BookViewModel model)
        {
            var book = new Book
            {
                Title = model.Title,
                Author = model.Author,
                ISBN = model.ISBN,
                PublishedDate = model.PublishedDate,
                Publisher=model.Publisher,
                NumberOfPages = model.NumberOfPages,
                Language = model.Language,
                Description = model.Description,
                Quantity = model.Quantity,
                CategoryId = model.CategoryId,
                IsActive = model.IsActive
            };
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> UpdateBookAsync(int id, BookViewModel model)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;
            book.Title = model.Title;
            book.Author = model.Author;
            book.ISBN = model.ISBN;
            book.PublishedDate = model.PublishedDate;
            book.Publisher = model.Publisher;
            book.NumberOfPages = model.NumberOfPages;
            book.Language = model.Language;
            book.Description = model.Description;
            book.Quantity = model.Quantity;
            book.CategoryId = model.CategoryId;
            book.IsActive = model.IsActive;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;
            context.Books.Remove(book);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<BookDetailsViewModel?> GetBookDetailsWithBorrowInfoAsync(int bookId)
        {
            var book = await context.Books
                .Include(b => b.Category)
                .Include(b => b.BorrowRecords)
                .ThenInclude(br => br.User)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null) return null;

            var borrowinfo = book.BorrowRecords?
                .OrderByDescending(br => br.BorrowDate)
                .Select(br => new BorrowRecordInfo
                {
                    BorrowerName = br.User.FullName,
                    BorrowDate = br.BorrowDate,
                    DueDate = br.DueDate,
                    ReturnDate = br.ReturnDate,
                    Status = br.Status.ToString(),
                    Remarks = br.Remarks,
                    FineAmount = br.FineAmount,
                }).ToList() ?? new List<BorrowRecordInfo>();

            return new BookDetailsViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate,
                Publisher = book.Publisher,
                NumberOfPages = book.NumberOfPages,
                Language = book.Language,
                Description = book.Description,
                Quantity = book.Quantity,
                CategoryName = book.Category?.Name ?? string.Empty,
                BorrowRecords = borrowinfo,
                IsActive = book.IsActive
            };
                
        }
    }
}