namespace LibraryManagementSystem.ViewModel
{
    public class BookDetailsViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string ISBN { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string Publisher { get; set; } = null!;
        public int NumberOfPages { get; set; }
        public string? Language { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public string? CategoryName { get; set; }
        public bool IsActive { get; set; }
       
        public List<BorrowRecordInfo> BorrowRecords { get; set; } = new List<BorrowRecordInfo>();
    }
}
