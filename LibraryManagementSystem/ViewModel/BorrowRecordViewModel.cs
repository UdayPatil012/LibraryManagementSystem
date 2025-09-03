namespace LibraryManagementSystem.ViewModel
{
    public class BorrowRecordViewModel
    {
        public int BorrowRecordId { get; set; }

        //Book Details
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;

        public string BookAuthor { get; set; } = string.Empty;

        public string BookISBN { get; set; } = string.Empty;

        //User Details
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
    }
}
