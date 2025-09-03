using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Service
{
    public class BorrowService : IBorrowService
    {
        private readonly LibraryDbContext context;

        public BorrowService(LibraryDbContext context)
        {
            this.context = context;
        }

        public async Task<(IEnumerable<BorrowRecord> Borrorecords, int TotalCount)> GetBorrowRecords()
        {
            string? SearchTerm = null;
            int pagenumber = 1;
            int pagesize = 10;

            var query = context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(br =>
                br.Book.Title.Contains(SearchTerm) ||
                br.Book.Author.Contains(SearchTerm) ||
                br.User.FullName.Contains(SearchTerm) ||
                br.User.Email.Contains(SearchTerm) ||
                br.User.Phone.Contains(SearchTerm));
            }

            var totalcount = await query.CountAsync();

            var borrowrecords = await query
                .OrderByDescending(br => br.BorrowDate)
                .Skip((pagenumber - 1) * pagesize)
                .Take(pagesize)
                .AsNoTracking()
                .ToListAsync();

            return (borrowrecords, totalcount);
        }

        public async Task<BorrowRecord?> GetBorrowRecordByIdAsync(int id)
        {
            return await context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .FirstOrDefaultAsync(br => br.BorrowRecordId == id);
        }

        public async Task<BorrowRecord> BorrowBookAsync(BorrowViewModel model, UserViewModel usage)
        {
            var book = await context.Books.FindAsync(model.BookId);

            if (book == null || book.Quantity <= 0)
            {
                throw new InvalidOperationException("No Copies Available");
            }

            book.Quantity -= 1;

            var user = await context.Users.FindAsync(usage.UserId);

            if (user == null)
            {
                throw new InvalidOperationException("User Does Not Exist");
            }

            var Borrowrecord = new BorrowRecord
            {
                BookId = book.BookId,
                UserId = user.UserId,
                BorrowDate = DateTime.UtcNow,
                DueDate = model.DueDate,
                Status = BorrowStatus.Borrowed,
                Remarks = null
            };

            context.BorrowRecords.Add(Borrowrecord);
            await context.SaveChangesAsync();
            return Borrowrecord;
        }

        public async Task<bool> ReturnBorrowedBookAsync(BorrowRecordInfo model)
        {
            var borrowrecord = await context.BorrowRecords
                              .Include(br => br.Book)
                              .FirstOrDefaultAsync(br => br.BorrowRecordId == model.BorrowRecordId);

            if (borrowrecord == null || borrowrecord.ReturnDate != null)
            {
                return false;
            }

            borrowrecord.ReturnDate = DateTime.UtcNow;
            borrowrecord.Remarks = model.Remarks;
            borrowrecord.FineAmount = model.FineAmount ?? 0;
            borrowrecord.Status = BorrowStatus.Returned;

            borrowrecord.Book.Quantity += 1;

            await context.SaveChangesAsync();
            return true;

        }
    }
}
