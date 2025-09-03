namespace LibraryManagementSystem.ViewModel
{
    public class BorrowRecordListViewModel
    {
        public IEnumerable<BorrowRecordViewModel> BorrowRecords { get; set; } = new List<BorrowRecordViewModel>();
        public string? SearchTerm { get; set; }
        public int PageNumber { get; set; } 
        public int TotalPages { get; set; }
    }
}
