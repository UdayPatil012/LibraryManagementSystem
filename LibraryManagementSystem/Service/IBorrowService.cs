using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;

namespace LibraryManagementSystem.Service
{
    public interface IBorrowService
    {
        Task<(IEnumerable<BorrowRecord> Borrorecords, int TotalCount)> GetBorrowRecords();
        Task<BorrowRecord?> GetBorrowRecordByIdAsync(int id);

        Task<BorrowRecord> BorrowBookAsync(BorrowViewModel model, UserViewModel usage);
        Task<bool> ReturnBorrowedBookAsync(BorrowRecordInfo model);
    }
}
