namespace LibraryManagementSystem.ViewModel
{
    public class BorrowRecordInfo
    {
        public int BorrowRecordId { get; set; }
        public string BorrowerName { get; set; }=null!;
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }=null!;

        public string? Remarks { get; set; }

        public decimal? FineAmount { get; set; }
        public string? BookTitle { get; set; }
        public string? BookAuthor { get; set; }

    }
}
